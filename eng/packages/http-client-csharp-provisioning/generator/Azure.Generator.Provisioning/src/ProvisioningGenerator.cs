// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management;
using Azure.Generator.Provisioning.Utilities;
using Azure.Generator.Provisioning.Visitors;
using Azure.Provisioning.Primitives;
using Microsoft.CodeAnalysis;
using Microsoft.TypeSpec.Generator;
using System;
using System.ComponentModel.Composition;

namespace Azure.Generator.Provisioning
{
    /// <summary>
    /// The Azure provisioning generator to generate Azure.Provisioning.* libraries
    /// that produce ProvisionableResource subclasses with BicepValue&lt;T&gt; properties.
    /// </summary>
    [Export(typeof(CodeModelGenerator))]
    [ExportMetadata(GeneratorMetadataName, nameof(ProvisioningGenerator))]
    public class ProvisioningGenerator : ManagementClientGenerator
    {
        private static ProvisioningGenerator? _instance;
        private ProvisioningOutputLibrary? _outputLibrary;
        private EnumValueCustomizationResolver? _enumValueCustomizationResolver;
        private ProvisioningInputLibrary? _inputLibrary;
        private bool? _isStablePackage;

        /// <summary>
        /// Gets the singleton instance of the provisioning generator.
        /// </summary>
        public static new ProvisioningGenerator Instance
            => _instance ?? throw new InvalidOperationException("ProvisioningGenerator is not loaded.");

        /// <summary>
        /// Initializes a new instance of the <see cref="ProvisioningGenerator"/> class.
        /// </summary>
        /// <param name="context">The generator context.</param>
        [ImportingConstructor]
        public ProvisioningGenerator(GeneratorContext context) : base(context)
        {
            TypeFactory = new ProvisioningTypeFactory();
            _instance = this;
        }

        /// <inheritdoc/>
        public override ProvisioningOutputLibrary OutputLibrary => _outputLibrary ??= new ProvisioningOutputLibrary();

        /// <inheritdoc/>
        public override ProvisioningInputLibrary InputLibrary => _inputLibrary ??= new ProvisioningInputLibrary(Configuration.OutputDirectory);

        /// <inheritdoc/>
        public override ProvisioningTypeFactory TypeFactory { get; }

        internal EnumValueCustomizationResolver EnumValueCustomizationResolver => _enumValueCustomizationResolver ??= new();

        internal bool IsStablePackage
        {
            get => _isStablePackage ??= ApiVersionHelpers.IsStablePackage(Configuration.OutputDirectory, Configuration.PackageName);
            set => _isStablePackage = value;
        }

        /// <inheritdoc/>
        protected override void Configure()
        {
            AddCustomCodeAttributeProvider(OutputLibrary.CodeGenEnumValueAttributeDefinition);
            base.Configure();
            // Add Azure.Provisioning symbols so Roslyn can resolve types without full namespace
            AddMetadataReference(MetadataReference.CreateFromFile(typeof(ProvisionableConstruct).Assembly.Location));
            // Provisioning models don't use C# model inheritance (all extend ProvisionableConstruct),
            // so the mgmt visitor that strips inherited properties is not applicable.
            RemoveVisitor("InheritableSystemObjectModelVisitor");
            // Remove the "Data" suffix that the mgmt ResourceVisitor appends to resource models
            AddVisitor(new ResourceDataSuffixVisitor());
            AddVisitor(new ExperimentalFlattenedPropertyVisitor());
        }
    }
}
