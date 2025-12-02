
using Godot;
using System;
using System.Collections;
using System.Linq;

public partial class D1 : Node
{
	[Export]
	public TextFileResource InputFileResource;
	[Export]
	public Label AnswerLabel;
	[Export]
	public Label CurrentSteps;
	[Export]
	public ProgressBar ProgressBar;

	private IEnumerator _process;


	public override void _Ready()
	{
		_process = Day1();

	}

	private IEnumerator Day1()
	{
		string inputs = InputFileResource.GetContent();
		GD.Print("Day 1 Input:");
		// GD.Print(inputs);

		var lockValue = 50;
		var numberOftimesAt0 = 0;
		var stopWatch = new System.Diagnostics.Stopwatch();
		stopWatch.Start();

		var currentInputIndex = 0;

		foreach (var input in inputs.Split('\n'))
		{
			if (string.IsNullOrWhiteSpace(input))
				continue;

			var direction = input[0] == 'L' ? -1 : 1;
			var steps = int.Parse(input[1..]);
			// GD.Print($"Direction: {direction}, Steps: {steps}");
			// var stepsPerFrame = (int)(Math.Floor(steps / 100f) + 1) * 42; // Dynamic steps per frame based on total steps
			var stepsPerFrame = 1; // Fixed steps per frame
			while (steps > 0)
			{
				var stepsThisFrame = Math.Min(stepsPerFrame, steps);

				for (int i = 0; i < stepsThisFrame; i++)
				{
					lockValue += direction;
					if (lockValue < 0)
						lockValue = 99;
					else if (lockValue > 99)
						lockValue = 0;

					if (lockValue == 0)
					{
						numberOftimesAt0++;
					}
				}

				steps -= stepsThisFrame;
				ProgressBar.Value = lockValue;
				AnswerLabel.Text = $"Times at 0: {numberOftimesAt0}";
				CurrentSteps.Text = $"[{currentInputIndex}] Steps Remaining: {steps}";
				// yield return null;
			}
			currentInputIndex++;


			GD.Print($"Completed input {currentInputIndex} at lock value {lockValue}");
		}

		stopWatch.Stop();
		GD.Print($"Day 1 Complete! Times at 50: {numberOftimesAt0} in {stopWatch.ElapsedMilliseconds} ms");
		yield return null;
	}

	public override void _Process(double delta)
	{
		if (_process != null && !_process.MoveNext())
		{
			_process = null;
		}
	}
}
