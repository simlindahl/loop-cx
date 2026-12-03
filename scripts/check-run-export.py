#!/usr/bin/env python3
"""Check the schema and independent consumer against synthetic and projected documents."""
import copy
import importlib.util
import json
import sys
import tempfile
from pathlib import Path
from jsonschema import Draft202012Validator, FormatChecker

root = Path(__file__).resolve().parent.parent
spec = importlib.util.spec_from_file_location("consumer", root / "scripts/parse-run-export.py")
consumer = importlib.util.module_from_spec(spec)
spec.loader.exec_module(consumer)
schema = json.loads((root / "docs/export/run-v1.schema.json").read_text(encoding="utf-8"))
Draft202012Validator.check_schema(schema)
validator = Draft202012Validator(schema, format_checker=FormatChecker())
validators = {1: validator, 2: Draft202012Validator(json.loads((root / "docs/export/run-v2.schema.json").read_text(encoding="utf-8")), format_checker=FormatChecker())}
validators[3] = Draft202012Validator(json.loads((root / "docs/export/run-v3.schema.json").read_text(encoding="utf-8")), format_checker=FormatChecker())
paths = [root / "docs/export/sample-v1.json", root / "docs/export/sample-current-v1.json", root / "docs/export/sample-current-v2.json", root / "docs/export/sample-ghost-v3.json"] + [Path(value) for value in sys.argv[1:]]
for path in paths:
    document = json.loads(path.read_text(encoding="utf-8"))
    validator = validators[document["schemaVersion"]]
    validator.validate(document)
    reconstructed = consumer.read_export(path)
    run = document["run"]
    if document["schemaVersion"] == 3:
        assert reconstructed["checkpoint"] == run["checkpoint"] and reconstructed["frozenReference"] == run["checkpoint"]["Reference"]
        assert reconstructed["locations"] == run["locations"] and reconstructed["heartRate"] == run["heartRate"]
        assert reconstructed["heartRateAggregates"] is None
        mutations = [lambda d:d.update(schemaVersion=True), lambda d:d.update(activityKind="core"),
                     lambda d:d["run"]["checkpoint"].update(Origin={"Version":True,"Kind":1}),
                     lambda d:d["run"]["checkpoint"].update(Origin={"Version":1,"Kind":True}),
                     lambda d:d["run"]["checkpoint"].update(Origin={"Version":2,"Kind":1}),
                     lambda d:d["run"]["checkpoint"].update(Origin={"Version":1,"Kind":99}),
                     lambda d:d["run"]["checkpoint"]["Snapshot"]["Clock"].update(TrainingActive="00:00:11"),
                     lambda d:d["run"]["checkpoint"].update(ObservedBootMilliseconds=99999),
                     lambda d:d["run"].update(id="99999999-9999-4999-8999-999999999999"),
                     lambda d:d["run"].update(status="interrupted",localSavedPartUtc=None)]
        if run["checkpoint"]["Reference"] is not None:
            mutations.append(lambda d:d["run"]["checkpoint"]["Reference"]["Route"].update(Id="99999999-9999-4999-8999-999999999999"))
        if run["events"]:
            mutations.append(lambda d:d["run"]["events"][0]["checkpoint"].update(Origin={"Version":1,"Kind":2}))
        supported=copy.deepcopy(document)
        supported["run"]["checkpoint"]["Origin"]={"Version":1,"Kind":3}
        for event in supported["run"]["events"]: event["checkpoint"]["Origin"]={"Version":1,"Kind":3}
        validator.validate(supported)
        with tempfile.TemporaryDirectory() as temporary:
            target=Path(temporary)/"origin-ghost.json";target.write_text(json.dumps(supported),encoding="utf-8",newline="\n")
            assert consumer.read_export(target)["checkpoint"]["Origin"]=={"Version":1,"Kind":3}
        for mutate in mutations:
            bad=copy.deepcopy(document); mutate(bad)
            with tempfile.TemporaryDirectory() as temporary:
                target=Path(temporary)/"bad-ghost.json";target.write_text(json.dumps(bad),encoding="utf-8",newline="\n")
                try: consumer.read_export(target)
                except (ValueError,KeyError,TypeError): pass
                else: raise AssertionError("Independent Ghost consumer accepted malformed/unsupported source")
        print("PASS schema + independent Ghost reconstruction/negative identity-clock-confirmation:",path.name)
        continue
    assert reconstructed["originalPlan"] == run["originalPlan"]
    assert reconstructed["terminalContext"] == run["checkpoint"].get("TerminalContext")
    known_checkpoint = "SchemaVersion" in run["checkpoint"]
    if known_checkpoint:
        assert reconstructed["snapshot"] == run["checkpoint"]["Snapshot"]
        assert len(reconstructed["resolvedPlan"]) == len(run["checkpoint"]["Plan"])
        assert reconstructed["activeTicks"] >= reconstructed["mainActiveTicks"]
    else:
        for key in ("snapshot", "resolvedPlan", "completedPhases", "statistics", "activeTicks", "mainActiveTicks", "phaseBoundaries", "startContext", "terminalContext"):
            assert reconstructed[key] is None
    assert reconstructed["locations"] == run["locations"]
    assert reconstructed["heartRate"] == run["heartRate"]
    invalid_cases = [lambda value: value.update(schemaVersion=True),
                     lambda value: value.update(schemaVersion=3),
                     lambda value: value["units"].update(distance="miles"),
                     lambda value: value["run"]["originalPlan"][0].update(Duration="bananas")]
    if known_checkpoint:
        invalid_cases.extend([lambda value: value["run"]["checkpoint"].pop("Plan"),
                              lambda value: value["run"]["checkpoint"].pop("Completed")])
    for mutate in invalid_cases:
        bad = copy.deepcopy(document)
        mutate(bad)
        assert not validator.is_valid(bad)
        with tempfile.TemporaryDirectory() as temporary:
            target = Path(temporary) / "bad.json"
            target.write_text(json.dumps(bad), encoding="utf-8", newline="\n")
            try:
                consumer.read_export(target)
            except (ValueError, KeyError, TypeError):
                pass
            else:
                raise AssertionError("Consumer accepted malformed version, units or workout facts")
    if known_checkpoint and run["checkpoint"]["Snapshot"].get("Statistics") is not None:
        for kind in ("missing", "inconsistent"):
            bad = copy.deepcopy(document)
            total = bad["run"]["checkpoint"]["Snapshot"]["Statistics"]["Total"]
            if kind == "missing":
                total.pop("ActiveTime")
                assert not validator.is_valid(bad)
            else:
                total["UnknownGpsActiveTime"] = "00:00:00"
            with tempfile.TemporaryDirectory() as temporary:
                target = Path(temporary) / "bad-statistics.json"
                target.write_text(json.dumps(bad), encoding="utf-8", newline="\n")
                try:
                    consumer.read_export(target)
                except (ValueError, KeyError, TypeError):
                    pass
                else:
                    raise AssertionError("Consumer accepted missing or nonconserving statistics")
    print("PASS schema + independent reconstruction:", path.name)

validator = validators[1]
current = json.loads((root / "docs/export/sample-current-v1.json").read_text(encoding="utf-8"))
terminal = {"TerminalPreviousPhaseIndex": 2, "ObservedTimeZoneId": "Europe/Stockholm",
            "ObservedUtcOffsetSeconds": 3600, "EffectiveUtcOffsetSeconds": 7200,
            "Provenance": "terminal-observed-zone-rules-v1"}
current["run"]["checkpoint"]["TerminalContext"] = terminal
validator.validate(current)
with tempfile.TemporaryDirectory() as temporary:
    target = Path(temporary) / "terminal-context.json"
    target.write_text(json.dumps(current), encoding="utf-8", newline="\n")
    assert consumer.read_export(target)["terminalContext"] == terminal
print("PASS additive terminal-zone provenance reconstructed without current-zone fallback")

legacy = json.loads((root / "docs/export/sample-v1.json").read_text(encoding="utf-8"))
legacy["run"]["checkpoint"] = {"legacy": "retained exactly"}
validator.validate(legacy)
with tempfile.TemporaryDirectory() as temporary:
    target = Path(temporary) / "legacy.json"
    target.write_text(json.dumps(legacy), encoding="utf-8", newline="\n")
    reconstructed = consumer.read_export(target)
    assert reconstructed["resolvedPlan"] is None and reconstructed["statistics"] is None
    assert reconstructed["phaseBoundaries"] is None and reconstructed["startContext"] is None
    assert reconstructed["terminalContext"] is None
print("PASS explicit unknown legacy checkpoint without fabricated current facts")

race = json.loads((root / "docs/export/sample-v1.json").read_text(encoding="utf-8"))
race_run = race["run"]
race_phase = {"Kind": 1, "Duration": None, "TargetRpe": None}
race_run["template"] = {"TemplateId": "C2", "Source": "LOOP Core", "Category": "continuous",
                        "TemplateRevision": 3, "ProtocolId": "C2.3", "ProtocolRevision": 1,
                        "IntendedHeartRateZone": None}
race_run["originalPlan"] = [race_phase]
race_run["checkpoint"]["Plan"] = [race_phase]
race_run["checkpoint"]["Snapshot"]["RemainingSeconds"] = None
with tempfile.TemporaryDirectory() as temporary:
    target = Path(temporary) / "manual-race.json"
    for protocol in ("C2.3", "C2.2"):
        race_run["template"]["ProtocolId"] = protocol
        validator.validate(race)
        target.write_text(json.dumps(race), encoding="utf-8", newline="\n")
        parsed = consumer.read_export(target)
        assert parsed["resolvedPlan"] == [{"kind": "Work", "durationTicks": None, "targetRpe": None}]
        assert parsed["template"]["ProtocolId"] == protocol
    invalid_templates = [race_run["template"] | {field: value} for field, value in
                         (("ProtocolId", "C2.1"), ("ProtocolId", "C2.4"), ("ProtocolRevision", True),
                          ("TemplateId", "C1"), ("IntendedHeartRateZone", 2),
                          ("Targets", {"Mode": 2, "Work": 2}))]
    for field, value in [("template", template) for template in invalid_templates] + [
            ("originalPlan", [race_phase, race_phase]),
            ("originalPlan", [{"Kind": 1, "Duration": "00:45:00", "TargetRpe": 4}])]:
        wrong = copy.deepcopy(race)
        wrong["run"][field] = value
        target.write_text(json.dumps(wrong), encoding="utf-8", newline="\n")
        try:
            consumer.read_export(target)
        except ValueError:
            pass
        else:
            raise AssertionError("Consumer accepted unsupported manual Race phase")
print("PASS manual Race preserves frozen identity, one phase and no countdown")

route = json.loads((root / "docs/export/sample-current-v2.json").read_text(encoding="utf-8"))
for mutation in ("boolean-version", "future", "different-run", "rejected-link"):
    bad = copy.deepcopy(route)
    points = bad["run"]["locations"]
    assert len(points) >= 2
    fact = points[1]["provenance"]
    if mutation == "boolean-version": fact["version"] = True
    elif mutation == "future": fact["drawablePredecessor"] = 999
    elif mutation == "different-run": fact["runId"] = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"
    else: fact["outcome"] = "rejected"
    with tempfile.TemporaryDirectory() as temporary:
        target = Path(temporary) / "bad-route.json"
        target.write_text(json.dumps(bad), encoding="utf-8", newline="\n")
        try: consumer.read_export(target)
        except (ValueError, KeyError, TypeError): pass
        else: raise AssertionError("Consumer accepted malformed route " + mutation)
print("PASS: v2 independent provenance rejects boolean versions, forward/cross-run and invalid links")

with tempfile.TemporaryDirectory() as temporary:
    fixture = copy.deepcopy(route)
    snapshot = fixture["run"]["checkpoint"]["Snapshot"]
    snapshot["Distance"] = {"SplitPolicy": {"Version": 1, "Basis": "Distance", "Interval": 1000}}
    target = Path(temporary) / "split-policy.json"
    validators[2].validate(fixture)
    target.write_text(json.dumps(fixture), encoding="utf-8", newline="\n")
    assert consumer.read_export(target)["snapshot"]["Distance"] == snapshot["Distance"]

    for basis, interval, valid_shape in (("Distance", 750, False), ("Time", True, False),
                                        ("Time", 31, False), ("Distance", 1500, True)):
        snapshot["Distance"]["SplitPolicy"].update(Basis=basis, Interval=interval)
        assert validators[2].is_valid(fixture) == valid_shape
        target.write_text(json.dumps(fixture), encoding="utf-8", newline="\n")
        try:
            consumer.read_export(target)
        except ValueError:
            pass
        else:
            raise AssertionError("Consumer accepted incompatible policy " + str(snapshot["Distance"]))
print("PASS: v2 frozen split policy rejects unsupported bounds and incompatible stored intervals")

checkpoint = copy.deepcopy(route["run"]["checkpoint"])
snapshot = checkpoint["Snapshot"]
snapshot["Distance"] = {"SplitPolicy": {"Version": 2, "Basis": "Intervals", "Interval": 0}}
assert consumer.split_policy(snapshot) == snapshot["Distance"]["SplitPolicy"]

try:
    consumer.reconstruct_checkpoint(checkpoint)
except ValueError as error:
    assert "disagree with completed Work and Recovery" in str(error)
else:
    raise AssertionError("Consumer accepted distance splits under an interval policy")

snapshot["Statistics"]["CompletedSplits"] = [copy.deepcopy(snapshot["Statistics"]["Main"])]
intervals = consumer.reconstruct_checkpoint(checkpoint)["statistics"]["completedSplits"]
assert len(intervals) == 1 and intervals[0]["activeTicks"] == 10 * consumer.TICKS
print("PASS: v2 interval policy validates recorded split duration against the owning phase")
