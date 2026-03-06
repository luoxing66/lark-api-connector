using System.Text.Json;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateSlimBuilder(args);
builder.Services.AddHttpClient();
var app = builder.Build();

app.UseStaticFiles();

app.MapPost("/api/table_meta", async (JsonObject request, HttpClient httpClient) =>
{
	var url = string.Empty;
	try
	{
		var paramsJson = request["params"]!.ToString();
		var configJson = JsonNode.Parse(paramsJson)!["datasourceConfig"]!.ToString();
		var config = JsonNode.Parse(configJson);
		url = config!["table_meta"]!.ToString();
	}
	catch (Exception e)
	{
		return Results.Json(new { code = 1254400, msg = JsonSerializer.Serialize(new { zh = e.Message, en = e.Message }), data = new { } });
	}

	try
	{
		var response = await httpClient.PostAsJsonAsync(url, request);
		response.EnsureSuccessStatusCode();
		var result = await response.Content.ReadAsStringAsync();
		return Results.Content(result, "application/json; charset=utf-8");
	}
	catch (Exception e)
	{
		return Results.Json(new { code = 1254500, msg = JsonSerializer.Serialize(new { zh = e.Message, en = e.Message }), data = new { } });
	}
});

app.MapPost("/api/records", async (JsonObject request, HttpClient httpClient) =>
{
	var url = string.Empty;
	try
	{
		var paramsJson = request["params"]!.ToString();
		var configJson = JsonNode.Parse(paramsJson)!["datasourceConfig"]!.ToString();
		var config = JsonNode.Parse(configJson);
		url = config!["table_record"]!.ToString();
	}
	catch (Exception e)
	{
		return Results.Json(new { code = 1254400, msg = JsonSerializer.Serialize(new { zh = e.Message, en = e.Message }), data = new { } });
	}

	try
	{
		var response = await httpClient.PostAsJsonAsync(url, request);
		response.EnsureSuccessStatusCode();
		var result = await response.Content.ReadAsStringAsync();
		return Results.Content(result, "application/json; charset=utf-8");
	}
	catch (Exception e)
	{
		return Results.Json(new { code = 1254500, msg = JsonSerializer.Serialize(new { zh = e.Message, en = e.Message }), data = new { } });
	}
});

app.Run();

internal record LarkRequest(string Params, string Context);