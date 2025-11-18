namespace VisualEditor.DocumentModel.Metadata;

public interface IPropertySchemaProvider
{
    PropertySchema[] GetProperties(Type controlType);
}
