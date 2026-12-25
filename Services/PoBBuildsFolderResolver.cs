using PoBBridge.Models;

namespace PoBBridge.Services;

public static class PoBBuildsFolderResolver
{
    public static BuildsFolder GetBuildsPath(string? path, string? useSamples)
    {
        string? warning = null;

        if (!string.IsNullOrWhiteSpace(useSamples))
        {
            if (
                useSamples == "1"
                || string.Equals(useSamples, "true", StringComparison.OrdinalIgnoreCase)
            )
            {
                if (!string.IsNullOrWhiteSpace(path))
                    warning =
                        "WARNING: These are sample builds, not the user's. POB_BUILDS_PATH is set but ignored because POB_USE_SAMPLES is on.";

                return new BuildsFolder(
                    Path.Combine(AppContext.BaseDirectory, "samples"),
                    warning,
                    true
                );
            }
            else if (
                useSamples != "0"
                && !string.Equals(useSamples, "false", StringComparison.OrdinalIgnoreCase)
            )
            {
                warning =
                    "WARNING: POB_USE_SAMPLES is set to a value different than '1' or 'true', ignoring.";
            }
        }

        if (!string.IsNullOrWhiteSpace(path))
        {
            return new BuildsFolder(path, warning, false);
        }

        return new BuildsFolder(null, warning, false);
    }
}
