# To do

Notes on little touches to implement, and ideas for how to do some of the big feaures

## Bugs

 * [x] Fleet of a single ship forming when disbanded fleet members move away
   Spec: [single-ship fleet after disband](docs/specs/single-ship-fleet-after-disband.md)
 
## Unit tests

The original note says there are **9** passing tests. On 2026-11-30, all **28** checked-in MSTest methods passed.
Spec: [test-suite baseline](docs/specs/test-suite-baseline.md)

## Planet capture

[x] When a ship stops moving at a non-friendly planet, begin capture. Uninhabited planets are captured instantly; inhabited planets require one uncontested week.
Spec: [planet capture on arrival](docs/specs/planet-capture-on-arrival.md)

## Weekly report

 *	If a ship was built, offer keystroke to Rename it
	This should change designation but not Design Name
	I.e. Terran drone df12ec -> Terran drone Victory
	Spec: [rename newly built ship](docs/specs/weekly-report-ship-rename.md)
	
## Tech

 + Abstract the output device - one for interactive console, one for stdout, possibility of future options like web. Allow more tests to run properly without interactive console.
   Spec: [output device abstraction](docs/specs/output-device-abstraction.md)

## Agentic development docs

See [docs/README.md](docs/README.md) for the documentation map and contributor workflow, and [the gap assessment](docs/assessment.md) for current risks and missing coverage.
 