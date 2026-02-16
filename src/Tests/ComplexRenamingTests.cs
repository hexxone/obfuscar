using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Obfuscar.Metadata.Mutable;
using Xunit;

namespace ObfuscarTests
{
    public class ComplexRenamingTests
    {
        [Fact]
        public void CheckComplexRenaming()
        {
            string outputPath = TestHelper.OutputPath;
            string xml = string.Format(
                @"<?xml version='1.0'?>" +
                @"<Obfuscator>" +
                @"<Var name='InPath' value='{0}' />" +
                @"<Var name='OutPath' value='{1}' />" +
                @"<Var name='KeepPublicApi' value='false' />" +
                @"<Var name='RenameParameters' value='true' />" +
                @"<Var name='RenameVariables' value='true' />" +
                @"<Var name='HideStrings' value='false' />" +
                @"<Module file='$(InPath){2}ComplexRenaming.dll' />" +
                @"</Obfuscator>", TestHelper.InputPath, outputPath, Path.DirectorySeparatorChar);

            TestHelper.BuildAndObfuscate("ComplexRenaming", string.Empty, xml);
            AssemblyDefinition assmDef = AssemblyDefinition.ReadAssembly(
                Path.Combine(outputPath, "ComplexRenaming.dll"));

            var allMethods = assmDef.MainModule.Types.SelectMany(t => t.Methods).ToList();

            // SimpleMethod - 2 params: (int, string)
            var simpleMethod = allMethods.FirstOrDefault(m => m.Parameters.Count == 2 && m.GenericParameters.Count == 0 && m.Parameters[0].ParameterType.Name == "Int32");
            Assert.NotNull(simpleMethod);
            Assert.Equal("A", simpleMethod.Parameters[0].Name);
            Assert.Equal("a", simpleMethod.Parameters[1].Name);

            // Let's find GenericMethod more flexibly
            var genericMethod = allMethods.FirstOrDefault(m => m.GenericParameters.Count > 0);
            if (genericMethod == null) {
                var info = string.Join("\n", allMethods.Select(m => $"{m.Name} GP:{m.GenericParameters.Count}"));
                throw new Exception($"No generic methods found. Methods:\n{info}");
            }

            Assert.Equal(2, genericMethod.GenericParameters.Count);
            Assert.Equal("A", genericMethod.Parameters[0].Name);
            Assert.Equal("a", genericMethod.Parameters[1].Name);
            Assert.Equal("B", genericMethod.GenericParameters[0].Name);
            Assert.Equal("b", genericMethod.GenericParameters[1].Name);

            // MethodWithAttribute
            var methodWithAttr = allMethods.FirstOrDefault(m => m.Parameters.Count == 1 && m.Parameters[0].CustomAttributes.Count > 0);
            Assert.NotNull(methodWithAttr);
            Assert.Equal("p1", methodWithAttr.Parameters[0].Name);
        }

        [Fact]
        public void CheckRenamingDisabled()
        {
            string outputPath = TestHelper.OutputPath;
            string xml = string.Format(
                @"<?xml version='1.0'?>" +
                @"<Obfuscator>" +
                @"<Var name='InPath' value='{0}' />" +
                @"<Var name='OutPath' value='{1}' />" +
                @"<Var name='KeepPublicApi' value='false' />" +
                @"<Var name='RenameParameters' value='false' />" +
                @"<Var name='RenameVariables' value='false' />" +
                @"<Var name='HideStrings' value='false' />" +
                @"<Module file='$(InPath){2}ComplexRenaming.dll' />" +
                @"</Obfuscator>", TestHelper.InputPath, outputPath, Path.DirectorySeparatorChar);

            TestHelper.BuildAndObfuscate("ComplexRenaming", string.Empty, xml);
            AssemblyDefinition assmDef = AssemblyDefinition.ReadAssembly(
                Path.Combine(outputPath, "ComplexRenaming.dll"));

            var allMethods = assmDef.MainModule.Types.SelectMany(t => t.Methods).ToList();
            var simpleMethod = allMethods.First(m => m.Parameters.Count == 2 && m.GenericParameters.Count == 0 && m.Parameters[0].ParameterType.Name == "Int32");

            Assert.True(string.IsNullOrEmpty(simpleMethod.Parameters[0].Name));
        }
    }
}
