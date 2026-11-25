using System.Text.RegularExpressions;

public static class TextUtils
{
    // Adds spaces before capital letters: "DoubleJump" -> "Double Jump", "CastSpell" -> "Cast Spell"
    public static string Nicify(string name)
    {
        return Regex.Replace(name, "(?<!^)([A-Z])", " $1");
    }
}
