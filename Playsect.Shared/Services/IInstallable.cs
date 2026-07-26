namespace Playsect.Shared.Services;

public interface IInstallable
{
    public Task Install(CancellationToken cancellationToken);
    public Task Uninstall(CancellationToken cancellationToken);
    
}