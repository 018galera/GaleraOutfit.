using System.Text.Json;

namespace GaleraOutfit.Services
{
    public class ViaCepResponse
    {
        public string Cep { get; set; }
        public string Logradouro { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Localidade { get; set; }
        public string Uf { get; set; }
        public bool Erro { get; set; }
    }

    public class ViaCepService
    {
        private readonly HttpClient _httpClient;

        public ViaCepService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ViaCepResponse> BuscarEnderecoPorCep(string cep)
        {
            try
            {
                cep = new string(cep.Where(char.IsDigit).ToArray());

                if (cep.Length != 8)
                    return null;

                var url = $"https://viacep.com.br/ws/{cep}/json/";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var endereco = JsonSerializer.Deserialize<ViaCepResponse>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (endereco != null && endereco.Erro)
                        return null;

                    return endereco;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}