// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using CoreJ2K;
using CoreJ2K.Util;
using DripSharp.PdfCarton.PdModel;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>The JPEG 2000 codec uses only its own classes, not DLLs beside the application.</summary>
public sealed class JpxPlugInTests {
    [Fact]
    public void ADllBesideTheApplicationIsNotLoaded() {
        var name = $"CoreJ2K.Planted{Guid.NewGuid():N}";
        var planted = Path.Combine(AppContext.BaseDirectory, name + ".dll");
        var assembly =
            new PersistedAssemblyBuilder(new AssemblyName(name), typeof(object).Assembly);
        assembly.DefineDynamicModule(name);
        // A copy of the library, because static constructors run once.
        var context = new AssemblyLoadContext(name, isCollectible: true);
        try {
            assembly.Save(planted);
            var factory = context
                .LoadFromAssemblyPath(typeof(PDDocument).Assembly.Location)
                .GetType("CoreJ2K.Util.ImageFactory", throwOnError: true)!;
            Assert.NotEqual(typeof(ImageFactory), factory);

            RuntimeHelpers.RunClassConstructor(factory.TypeHandle);
            var convert = factory.GetMethod(
                "ToPortableImageSource",
                BindingFlags.Static | BindingFlags.NonPublic
            )!;
            Assert.Null(convert.Invoke(null, [new object()]));

            Assert.DoesNotContain(
                AppDomain.CurrentDomain.GetAssemblies(),
                loaded => loaded.GetName().Name == name
            );
        } finally {
            context.Unload();
            try {
                File.Delete(planted);
            } catch (UnauthorizedAccessException) {
                // Windows keeps a loaded DLL open. The test has failed by then.
            }
        }
    }

    [Fact]
    public void ImagesInFilesAreRead() {
        var folder = Directory.CreateTempSubdirectory("pdfcarton-jpx-");
        try {
            var path = Path.Combine(folder.FullName, "image.jp2");
            var source = new InterleavedImageSource(3, 2, 1, 8, [false], [new int[6]]);
            File.WriteAllBytes(path, J2kImage.ToBytes(source));

            Assert.Equal(3, J2kImage.FromFile(path).Width);
            Assert.Equal(path, FileInfoFactory.New(path).FullName);
        } finally {
            folder.Delete(recursive: true);
        }
    }
}
