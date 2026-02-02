using System.Reflection;
using Xunit;
using MailContainerTest.Services;
using MailContainerTest.Data;
using MailContainerTest.Types;

namespace MailContainerTest.Tests;

public class MailTransferServiceTests
{
    [Fact]
    public void MakeMailTransfer_ThrowsArgumentNullException_ForNullRequest()
    {
        var dataStore = new MailContainerDataStore();
        var service = new MailTransferService(dataStore);

        Assert.Throws<ArgumentNullException>(() => service.MakeMailTransfer(null!));
    }

    [Fact]
    public void MakeMailTransfer_ThrowsArgumentOutOfRangeException_ForUnsupportedMailType()
    {
        var dataStore = new MailContainerDataStore();
        var service = new MailTransferService(dataStore);

        var request = new MakeMailTransferRequest
        {
            SourceMailContainerNumber = "1",
            DestinationMailContainerNumber = "2",
            NumberOfMailItems = 1,
            TransferDate = DateTime.UtcNow,
            MailType = (MailType)4
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => service.MakeMailTransfer(request));
    }
}