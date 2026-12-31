// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Moved out of Generated because the source specification has not yet been migrated to TypeSpec.

#nullable disable

using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.ResourceManager.Resources.Models;

namespace Azure.ResourceManager.Resources.Mocking
{
    public partial class MockableResourcesArmClient
    {
        /// <summary>
        /// Gets an object representing a <see cref="TemplateSpecResource"/> along with the instance operations that can be performed on it but with no data.
        /// You can use <see cref="TemplateSpecResource.CreateResourceIdentifier" /> to create a <see cref="TemplateSpecResource"/> <see cref="ResourceIdentifier"/> from its components.
        /// </summary>
        /// <param name="id"> The resource ID of the resource to get. </param>
        /// <returns> Returns a <see cref="TemplateSpecResource"/> object. </returns>
        public virtual TemplateSpecResource GetTemplateSpecResource(ResourceIdentifier id)
        {
            TemplateSpecResource.ValidateResourceId(id);
            return new TemplateSpecResource(Client, id);
        }

        /// <summary>
        /// Gets an object representing a <see cref="TemplateSpecVersionResource"/> along with the instance operations that can be performed on it but with no data.
        /// You can use <see cref="TemplateSpecVersionResource.CreateResourceIdentifier" /> to create a <see cref="TemplateSpecVersionResource"/> <see cref="ResourceIdentifier"/> from its components.
        /// </summary>
        /// <param name="id"> The resource ID of the resource to get. </param>
        /// <returns> Returns a <see cref="TemplateSpecVersionResource"/> object. </returns>
        public virtual TemplateSpecVersionResource GetTemplateSpecVersionResource(ResourceIdentifier id)
        {
            TemplateSpecVersionResource.ValidateResourceId(id);
            return new TemplateSpecVersionResource(Client, id);
        }

        /// <summary>
        /// Gets an object representing an <see cref="ArmApplicationResource"/> along with the instance operations that can be performed on it but with no data.
        /// You can use <see cref="ArmApplicationResource.CreateResourceIdentifier" /> to create an <see cref="ArmApplicationResource"/> <see cref="ResourceIdentifier"/> from its components.
        /// </summary>
        /// <param name="id"> The resource ID of the resource to get. </param>
        /// <returns> Returns a <see cref="ArmApplicationResource"/> object. </returns>
        public virtual ArmApplicationResource GetArmApplicationResource(ResourceIdentifier id)
        {
            ArmApplicationResource.ValidateResourceId(id);
            return new ArmApplicationResource(Client, id);
        }

        /// <summary>
        /// Gets an object representing an <see cref="ArmApplicationDefinitionResource"/> along with the instance operations that can be performed on it but with no data.
        /// You can use <see cref="ArmApplicationDefinitionResource.CreateResourceIdentifier" /> to create an <see cref="ArmApplicationDefinitionResource"/> <see cref="ResourceIdentifier"/> from its components.
        /// </summary>
        /// <param name="id"> The resource ID of the resource to get. </param>
        /// <returns> Returns a <see cref="ArmApplicationDefinitionResource"/> object. </returns>
        public virtual ArmApplicationDefinitionResource GetArmApplicationDefinitionResource(ResourceIdentifier id)
        {
            ArmApplicationDefinitionResource.ValidateResourceId(id);
            return new ArmApplicationDefinitionResource(Client, id);
        }

        /// <summary>
        /// Gets an object representing a <see cref="JitRequestResource"/> along with the instance operations that can be performed on it but with no data.
        /// You can use <see cref="JitRequestResource.CreateResourceIdentifier" /> to create a <see cref="JitRequestResource"/> <see cref="ResourceIdentifier"/> from its components.
        /// </summary>
        /// <param name="id"> The resource ID of the resource to get. </param>
        /// <returns> Returns a <see cref="JitRequestResource"/> object. </returns>
        public virtual JitRequestResource GetJitRequestResource(ResourceIdentifier id)
        {
            JitRequestResource.ValidateResourceId(id);
            return new JitRequestResource(Client, id);
        }
    }
}
