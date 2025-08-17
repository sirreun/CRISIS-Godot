using Godot;
using System;

public partial class OtherUpdateAnimation : Node
{

    private string[] animationNames = { "west", "southwest", "south", "southeast", "east", "northeast", "north", "northwest" }; // used for old animations, might no t be right

    [Export]
    private AnimatedSprite2D _animatedSprite2D;

    /// <summary>
    /// Updates the player animation by dividing radians into sections for each of the eight animations.
    ///  Ratios (0f to 1f) determine how much weight a cardinal direction has compared to a non cardinal direction.
    /// </summary>
    /// <param name="_rotation"></param>
    private void UpdateAnimation(float _rotation)
    {
        
        float NESWRatio = 0.5f;
        float nonCardinalRatio = 1f - NESWRatio;

        float NESWDivision = ((float)Math.Tau * NESWRatio) / 4;
        float nonCardinalDivision = ((float)Math.Tau * nonCardinalRatio) / 4;

        int[] NESWModifier = { 1, 0, 2, 0, 3, 0, 4, 0 };
        int[] nonCardinalModifier = { 0, 1, 0, 2, 0, 3, 0, 4 };

        //float division = (2 * (float)Math.PI) / 8;
        int index = -1;
        for (int i = 0; i < 8; i++)
        {
            float threshold = ((float)Math.PI - (nonCardinalDivision * (nonCardinalModifier[i])) - (NESWDivision * NESWModifier[i]));
            float lowerThreshold = ((float)Math.PI - (nonCardinalDivision * (nonCardinalModifier[7])) - (NESWDivision * NESWModifier[7]));

            if (_rotation > threshold) // was (_rotation > Math.PI - (division  * i))
            {
                _animatedSprite2D.Animation = animationNames[i];
                index = i;
                break;
            }
            else if (_rotation <= lowerThreshold)
            {
                _animatedSprite2D.Animation = animationNames[7];
                index = 7;
            }
        }
        GD.Print(" Chosen Direction " + animationNames[index]);
    }
}
