using Proyecto_PrograAvanzadaWeb.Models;
using System.Text;
using System.Text.Json;

namespace Proyecto_PrograAvanzadaWeb.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> Registrar(Usuario usuario)
        {
            var data = new
            {
                nombre = usuario.Nombre,
                apellidos = usuario.Apellidos,
                correoElectronico = usuario.CorreoElectronico,
                contrasenna = usuario.Contrasenna
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/auth/registro", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<UsuarioSessionDTO> Login(Usuario usuario)
        {
            var data = new
            {
                correoElectronico = usuario.CorreoElectronico,
                contrasenna = usuario.Contrasenna
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/auth/login", content);

            if (!response.IsSuccessStatusCode)
                return null;

            var responseContent = await response.Content.ReadAsStringAsync();

            Console.WriteLine("=== LOGIN RESPONSE ===");
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Body:   {responseContent}");
            Console.WriteLine("======================");

            return JsonSerializer.Deserialize<UsuarioSessionDTO>(responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<(bool Exito, string Mensaje)> OlvidoContrasenna(string correoElectronico)
        {
            var data = new
            {
                correoElectronico = correoElectronico
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/auth/olvido-contrasenna", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, "No se pudo procesar la recuperación.");

            using var document = JsonDocument.Parse(responseContent);
            var mensaje = document.RootElement.GetProperty("mensaje").GetString() ?? "Proceso completado.";

            return (true, mensaje);
        }

        public async Task<AuthResponse> RestablecerContrasenna(string token, string nuevaContrasenna)
        {
            var data = new
            {
                token = token,
                nuevaContrasenna = nuevaContrasenna
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/auth/restablecer-contrasenna", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var error = JsonSerializer.Deserialize<AuthResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return error ?? new AuthResponse
                    {
                        Exito = false,
                        Mensaje = "No se pudo restablecer la contraseña."
                    };
                }
                catch
                {
                    return new AuthResponse
                    {
                        Exito = false,
                        Mensaje = "No se pudo restablecer la contraseña."
                    };
                }
            }

            try
            {
                var result = JsonSerializer.Deserialize<AuthResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new AuthResponse
                {
                    Exito = false,
                    Mensaje = "No se pudo procesar la respuesta del servidor."
                };
            }
            catch
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "No se pudo procesar la respuesta del servidor."
                };
            }
        }
        public async Task<AuthResponse> CambiarContrasenna(int usuarioId, string contrasennaActual, string nuevaContrasenna)
        {
            var data = new
            {
                usuarioId = usuarioId,
                contrasennaActual = contrasennaActual,
                nuevaContrasenna = nuevaContrasenna
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/auth/cambiar-contrasenna", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var error = JsonSerializer.Deserialize<AuthResponse>(responseContent, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return error ?? new AuthResponse
                    {
                        Exito = false,
                        Mensaje = "No se pudo cambiar la contraseña."
                    };
                }
                catch
                {
                    return new AuthResponse
                    {
                        Exito = false,
                        Mensaje = "No se pudo cambiar la contraseña."
                    };
                }
            }

            try
            {
                var result = JsonSerializer.Deserialize<AuthResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return result ?? new AuthResponse
                {
                    Exito = false,
                    Mensaje = "No se pudo procesar la respuesta del servidor."
                };
            }
            catch
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "No se pudo procesar la respuesta del servidor."
                };
            }
        }
    }
}