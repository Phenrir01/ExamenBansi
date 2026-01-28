using System.Buffers.Text;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace clsExamen.Data;

public class AccesoAPI : IAccesoDatos
{
    private bool disposedValue;
    private readonly string _baseURL;
    private HttpClient _httpClient;

    public AccesoAPI()
    {
        _baseURL = "http://localhost:5109";
    }

    public ResponseDTO ActualizarExamen(ExamenDTO examen)
    {
        ResponseDTO response = new();
        response = Task.Run(() => ActualizarDesdeAPI(examen)).GetAwaiter().GetResult();
        return response;
    }

    public ResponseDTO AgregarExamen(ExamenDTO examen)
    {
        ResponseDTO response = new();
        response = Task.Run(() => AgregarDesdeAPI(examen)).GetAwaiter().GetResult();
        return response;
    }
    public ResponseDTO EliminarExamen(int id)
    {
        ResponseDTO response = new();
        response = Task.Run(() => EliminarDesdeAPI(id)).GetAwaiter().GetResult();
        return response;
    }

    public DataTable ConsultarExamen(ExamenDTO examen)
    {
        List<ExamenDTO> examenes = new List<ExamenDTO>();
        DataTable result = new();

        examenes = Task.Run(() => ConsultarDesdeWebAPI(examen)).GetAwaiter().GetResult();

        if (examenes != null && examenes.Count > 0)
        {
            result.Columns.Add("IdExamen", typeof(int));
            result.Columns.Add("Nombre", typeof(string));
            result.Columns.Add("Descripcion", typeof(string));

            foreach (var item in examenes)
            {
                DataRow row = result.NewRow();
                row["IdExamen"] = item.IdExamen;
                row["Nombre"] = item.Nombre.ToString().Trim();
                row["Descripcion"] = item.Nombre.ToString().Trim();
                result.Rows.Add(row);
            }
        }
        return result;
    }

    private async Task<ResponseDTO> AgregarDesdeAPI(ExamenDTO examen)
    {
        var urlBuilder = new StringBuilder();
        urlBuilder.Append(_baseURL != null ? _baseURL.TrimEnd('/') : "")
                   .Append("/api/v1/examen");
        var url = urlBuilder.ToString();

        var client = _httpClient;

        try
        {
            using (var request = new HttpRequestMessage())
            {
                request.Content = new StringContent(JsonSerializer.Serialize(examen));
                request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");

                request.Method = new HttpMethod("POST");
                request.RequestUri = new Uri(url, System.UriKind.RelativeOrAbsolute);
                request.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));

                var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (response.StatusCode == System.Net.HttpStatusCode.Created)
                {
                    var responseBody = JsonSerializer.Deserialize<ResponseDTO>(responseText);
                    return responseBody;
                }
            }
        }
        finally
        {
        }
        return null;
    }

    private async Task<List<ExamenDTO>> ConsultarDesdeWebAPI(ExamenDTO examen)
    {
        var urlBuilder_ = new StringBuilder();
        urlBuilder_.Append(_baseURL != null ? _baseURL.TrimEnd('/') : "")
                   .Append("/api/v1/examen");
        var url = urlBuilder_.ToString();
        var client = _httpClient;
        try
        {
            using (var request = new HttpRequestMessage())
            {
                request.Method = new HttpMethod("GET");
                request.RequestUri = new Uri(url, System.UriKind.RelativeOrAbsolute);
                request.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
                var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (response.StatusCode == System.Net.HttpStatusCode.OK) // 200
                {
                    var responseBody = JsonSerializer.Deserialize<List<ExamenDTO>>(responseText);
                    return responseBody;

                }
            }
        }
        finally
        {
        }
        return null;
    }

    private async Task<ResponseDTO> ActualizarDesdeAPI(ExamenDTO examen)
    {
        var urlBuilder = new StringBuilder();
        urlBuilder.Append(_baseURL != null ? _baseURL.TrimEnd('/') : "")
                   .Append("/api/v1/examen/{id}");
        urlBuilder.Replace("{id}", Uri.EscapeDataString(examen.IdExamen.ToString()));
        var url = urlBuilder.ToString();

        var client = _httpClient;

        try
        {
            using (var request = new HttpRequestMessage())
            {
                request.Content = new StringContent(JsonSerializer.Serialize(examen));
                request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");

                request.Method = new HttpMethod("PUT");
                request.RequestUri = new Uri(url, System.UriKind.RelativeOrAbsolute);
                request.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
                var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var responseBody = JsonSerializer.Deserialize<ResponseDTO>(responseText);
                    return responseBody;
                }
            }
        }
        finally
        {
        }
        return null;
    }
    private async Task<ResponseDTO> EliminarDesdeAPI(int id)
    {
        var urlBuilder = new StringBuilder();
        urlBuilder.Append(_baseURL != null ? _baseURL.TrimEnd('/') : "")
                   .Append("/api/v1/examen/{id}");
        urlBuilder.Replace("{id}", Uri.EscapeDataString(id.ToString()));
        var url = urlBuilder.ToString();

        var client = _httpClient;

        try
        {
            using (var request = new HttpRequestMessage())
            {
                request.Method = new HttpMethod("DELETE");
                request.RequestUri = new Uri(url, System.UriKind.RelativeOrAbsolute);
                request.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));

                var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                var responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (response.StatusCode == System.Net.HttpStatusCode.OK) // 200
                {
                    var responseBody = JsonSerializer.Deserialize<ResponseDTO>(responseText);
                    return responseBody;
                }
                return default(ResponseDTO);
            }
        }
        finally
        {
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                // TODO: eliminar el estado administrado (objetos administrados)
            }

            // TODO: liberar los recursos no administrados (objetos no administrados) y reemplazar el finalizador
            // TODO: establecer los campos grandes como NULL
            disposedValue = true;
        }
    }

    // // TODO: reemplazar el finalizador solo si "Dispose(bool disposing)" tiene código para liberar los recursos no administrados
    // ~AccesoAPI()
    // {
    //     // No cambie este código. Coloque el código de limpieza en el método "Dispose(bool disposing)".
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // No cambie este código. Coloque el código de limpieza en el método "Dispose(bool disposing)".
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }


}
