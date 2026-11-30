# To do

Notes on little touches to implement, and ideas for how to do some of the big feaures

## Bugs

 * Fleet of a single ship forming when disbanded fleet members move away
 
## Unit tests

There are currenly: **9** unit tests and they **pass**!

## Planet capture

When a ship stops moving and its target is a non-friendly planet, begin planet capture
Uninhabited planets captured instantly?

## Weekly report

 *	If a ship was built, offer keystroke to Rename it
	This should change designation but not Design Name
	I.e. Terran drone df12ec -> Terran drone Victory
	
## Tech

 + Abstract the output device - one for interactive console, one for stdout, possibility of future options like web. Allow more tests to run properly without interactive console.
 