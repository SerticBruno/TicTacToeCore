using System.Text.Json;
using System.Text.Json.Serialization;

namespace TicTacToeCore.DTOs;

public class TicTacToeBoardConverter : JsonConverter<List<List<string>>>
{
    public override List<List<string>> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }

    public override void Write(Utf8JsonWriter writer, List<List<string>> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        
        for (int i = 0; i < value.Count; i++)
        {
            var rowBuilder = new System.Text.StringBuilder();
            
            for (int j = 0; j < value[i].Count; j++)
            {
                string cell = string.IsNullOrWhiteSpace(value[i][j]) ? " " : value[i][j];
                rowBuilder.Append(cell);
                
                if (j < value[i].Count - 1)
                {
                    rowBuilder.Append(" | ");
                }
            }
            
            writer.WriteStringValue(rowBuilder.ToString());
            
            if (i < value.Count - 1)
            {
                writer.WriteStringValue("---------");
            }
        }
        
        writer.WriteEndArray();
    }
}