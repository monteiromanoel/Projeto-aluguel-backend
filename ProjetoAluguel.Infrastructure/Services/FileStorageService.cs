using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProjetoAluguel.Infrastructure.Extensions;

namespace ProjetoAluguel.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly ILogger<FileStorageService> _logger;
        private readonly string _storagePath;

        public FileStorageService(ILogger<FileStorageService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _storagePath = configuration["FileStorage:Path"] ?? "wwwroot/uploads";

            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        public async Task<string> SaveFileAsync(Stream fileStream, string fileName)
        {
            try
            {
                var filePath = Path.Combine(_storagePath, fileName);

                using var fileStreamOutput = new FileStream(filePath, FileMode.Create);
                await fileStream.CopyToAsync(fileStreamOutput);

                _logger.LogInformation("Arquivo salvo: {FilePath}", filePath);
                return filePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar arquivo {FileName}", fileName);
                throw;
            }
        }

        public async Task<Stream> GetFileAsync(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_storagePath, fileName);

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"Arquivo não encontrado: {fileName}");
                }

                return new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter arquivo {FileName}", fileName);
                throw;
            }
        }

        public Task<bool> DeleteFileAsync(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_storagePath, fileName);
                
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation("Arquivo deletado: {FilePath}", filePath);
                    return Task.FromResult(true);
                }
                
                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar arquivo {FileName}", fileName);
                throw;
            }
        }
    }
}
