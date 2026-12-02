# AtomUI.Fonts.Shared

Shared font registration for AtomUI font packages on Avalonia. The package provides an idempotent registration helper for font package authors.

To use a font in an application, install its font package and call the package's AppBuilder extension. NuGet resolves this shared package through the font package's dependency.
