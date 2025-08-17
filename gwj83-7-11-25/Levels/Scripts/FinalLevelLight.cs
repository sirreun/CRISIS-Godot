using Godot;

public partial class FinalLevelLight : PointLight2D
{
	[Export] public PointLight2D TargetLight;
	private Timer timer;
	private bool bright = true;
	
	public override void _Ready()
	{
	
		
		timer = new Timer();
		AddChild(timer);
		timer.Timeout += Flicker;
		timer.WaitTime = GD.Randf() * .4f + 0.2f;
		timer.Start();
	}
	
	private void Flicker()
	{
		if (TargetLight != null)
		{
			bright = !bright;
			var tween = GetTree().CreateTween();
			tween.TweenProperty(TargetLight, "energy", bright ? 1.8f : 1f, 1.2f);
			timer.WaitTime = GD.Randf() * 0.8f + 0.2f;
		}
	}
}
