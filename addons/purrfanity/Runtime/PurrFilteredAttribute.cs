using System;

namespace PurrFanity
{
    /// <summary>
    /// Filters a string parameter before the method runs. On a method, it filters all of them.
    /// Calls from your C# code are filtered, needs PurrFanity.targets imported in your .csproj.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter, Inherited = false)]
    public sealed class PurrFilteredAttribute : Attribute
    {
        public PurrFilteredAttribute(ProfanityActionOverride action = ProfanityActionOverride.Profile, string profile = null) { }
    }
}
