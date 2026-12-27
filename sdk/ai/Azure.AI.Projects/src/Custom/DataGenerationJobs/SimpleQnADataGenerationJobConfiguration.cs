// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Azure.AI.Projects;

public partial class SimpleQnADataGenerationJobConfiguration
{
    /// <summary> The question types to generate. Used only for fine-tuning scenarios. </summary>
    [Experimental("AAIP001")]
    public IList<SimpleQnAFineTuningQuestionType> QuestionTypes { get; }
}
