using CliWrap.Buffered;

namespace Playsect.Shared.Contracts;

public interface IBisectable
{
    Task<BufferedCommandResult> BisectStart();
    Task<BufferedCommandResult> BisectReset();
    Task<BufferedCommandResult> BisectGood();
    Task<BufferedCommandResult> BisectBad();
    Task<BufferedCommandResult> BisectSkip();
    Task<BufferedCommandResult> CheckoutCommit(string revision);
    Task<BufferedCommandResult> GetCurrentBranchName();
    Task<BufferedCommandResult> GetRevisionHash(string revision = "HEAD");
}
