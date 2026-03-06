using System.Text.Json;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateSlimBuilder(args);
builder.Services.AddHttpClient();
var app = builder.Build();

app.UseStaticFiles();

app.MapPost("/api/table_meta", async (LarkRequest req, HttpClient httpClient) =>
{
	var url = string.Empty;
	try
	{
		var configJson = JsonNode.Parse(req.Params)!["datasourceConfig"]!.ToString();
		var config = JsonNode.Parse(configJson);
		url = config!["table_meta"]!.ToString();
	}
	catch (Exception e)
	{
		return Results.Json(new { code = 1254400, msg = new { zh = e.Message, en = e.Message } });
	}

	try
	{
		var response = await httpClient.PostAsJsonAsync(url, req, options: JsonSerializerOptions.Web);
		response.EnsureSuccessStatusCode();
		var result = await response.Content.ReadAsStringAsync();
		return Results.Json(result);
	}
	catch (Exception e)
	{
		return Results.Json(new { code = 1254500, msg = new { zh = e.Message, en = e.Message } });
	}
});

app.MapPost("/api/records", async (LarkRequest req, HttpClient httpClient) =>
{
	var url = string.Empty;
	try
	{
		var configJson = JsonNode.Parse(req.Params)!["datasourceConfig"]!.ToString();
		var config = JsonNode.Parse(configJson);
		url = config!["table_record"]!.ToString();
	}
	catch (Exception e)
	{
		return Results.Json(new { code = 1254400, msg = new { zh = e.Message, en = e.Message } });
	}

	try
	{
		var response = await httpClient.PostAsJsonAsync(url, req, options: JsonSerializerOptions.Web);
		response.EnsureSuccessStatusCode();
		var result = await response.Content.ReadAsStringAsync();
		return Results.Json(result);
	}
	catch (Exception e)
	{
		return Results.Json(new { code = 1254500, msg = new { zh = e.Message, en = e.Message } });
	}
});

app.Run();

internal record LarkRequest(string Params, string Context);