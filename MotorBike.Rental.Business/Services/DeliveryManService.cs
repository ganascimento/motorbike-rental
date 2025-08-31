using MotorBike.Rental.Business.Contracts.DeliveryMan;
using MotorBike.Rental.Business.Interfaces;
using MotorBike.Rental.Domain.Repositories;

namespace MotorBike.Rental.Business.Services;

public class DeliveryManService : IDeliveryManService
{
    private readonly IDeliveryManRepository _deliveryManRepository;

    public DeliveryManService(IDeliveryManRepository deliveryManRepository)
    {
        _deliveryManRepository = deliveryManRepository;
    }

    public async Task CreateAsync(CreateDeliveryManDto dto)
    {
        var entity = dto.Parse();
        var exists = await _deliveryManRepository.ExistsAsync(entity.Identifier, entity.Cnpj, entity.Cnh);
        if (exists)
            throw new KeyNotFoundException("Dados inválidos");

        if (!string.IsNullOrEmpty(dto.Imagem_cnh))
        {
            var filePath = await SaveImageAsync(dto.Imagem_cnh);
            entity.CnhImagePath = filePath;
        }

        await _deliveryManRepository.CreateAsync(entity);
    }

    public async Task UpdateImageAsync(string identifier, UpdateImageDeliveryManDto dto)
    {
        var deliveryMan = await _deliveryManRepository.GetByIdAsync(identifier);
        if (deliveryMan == null)
            throw new KeyNotFoundException("Dados inválidos");

        var filePath = await SaveImageAsync(dto.Imagem_cnh, deliveryMan.CnhImagePath);
        deliveryMan.CnhImagePath = filePath;

        await _deliveryManRepository.UpdateAsync(deliveryMan);
    }

    private async Task<string?> SaveImageAsync(string base64, string? oldName = null)
    {
        if (string.IsNullOrEmpty(base64))
            return null;

        var base64Parts = base64.Split(",");

        if (base64Parts.Count() != 2)
            throw new InvalidOperationException("Dados inválidos");

        string base64Data;
        var extension = "";
        var header = base64Parts[0];
        base64Data = base64Parts[1];

        if (header.Contains("image/png")) extension = ".png";
        else if (header.Contains("image/bmp")) extension = ".bmp";
        else throw new InvalidOperationException("Dados inválidos");

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine("wwwroot/cnh_images", fileName);

        if (!Directory.Exists(filePath))
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        byte[] fileBytes = Convert.FromBase64String(base64Data);
        await File.WriteAllBytesAsync(filePath, fileBytes);

        if (oldName != null)
        {
            filePath = Path.Combine("wwwroot/cnh_images", oldName);
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        return fileName;
    }
}