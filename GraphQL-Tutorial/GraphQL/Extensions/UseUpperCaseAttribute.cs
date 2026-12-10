using HotChocolate.Types.Descriptors;
using System.Reflection;

namespace GraphQLTutorial.GraphQL.Extensions;

public sealed class UseUpperCaseAttribute : ObjectFieldDescriptorAttribute
{
    protected override void OnConfigure(
    IDescriptorContext context,
    IObjectFieldDescriptor descriptor,
    MemberInfo? member)
    {
        descriptor.UseUpperCase();
    }

}
