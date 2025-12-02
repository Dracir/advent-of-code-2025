using Godot;

public class AnimatedValue
{
	public float Value;
	public float TargetValue;
	public float AnimationSpeed;

	public bool IsAnimating => !Mathf.IsEqualApprox(Value, TargetValue);

	public AnimatedValue(float initialValue, float animationSpeed)
	{
		Value = initialValue;
		TargetValue = initialValue;
		AnimationSpeed = animationSpeed;
	}

	public void Update(float delta)
	{
		if (Mathf.IsEqualApprox(Value, TargetValue))
			return;

		float direction = Mathf.Sign(TargetValue - Value);
		Value += direction * AnimationSpeed * delta;

		if ((direction > 0 && Value > TargetValue) || (direction < 0 && Value < TargetValue))
		{
			Value = TargetValue;
		}
	}
}