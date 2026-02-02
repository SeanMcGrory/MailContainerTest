using MailContainerTest.Data;
using MailContainerTest.Types;
using System.Configuration;

namespace MailContainerTest.Services
{
    public class MailTransferService : IMailTransferService
    {
        private readonly IMailContainerDataStore _dataStore;

        public MailTransferService(IMailContainerDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public MakeMailTransferResult MakeMailTransfer(MakeMailTransferRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            MailContainer mailContainer = _dataStore.GetMailContainer(request.SourceMailContainerNumber);

            var dataStoreType = ConfigurationManager.AppSettings["DataStoreType"];

            var result = new MakeMailTransferResult();

            var requiredAllowedMailType = GetRequiredAllowedMailType(request.MailType);

            if(!mailContainer.AllowedMailType.HasFlag(requiredAllowedMailType))
            {
                result.Success = false;
            }

            if (result.Success)
            {
                mailContainer.Capacity -= request.NumberOfMailItems;
                _dataStore.UpdateMailContainer(mailContainer);
            }

            return result;
        }


        private static AllowedMailType GetRequiredAllowedMailType(MailType mailType)
        {
            if (mailType == MailType.StandardLetter)
            {
                return AllowedMailType.StandardLetter;
            }

            if (mailType == MailType.LargeLetter)
            {
                return AllowedMailType.LargeLetter;
            }

            if (mailType == MailType.SmallParcel)
            {
                return AllowedMailType.SmallParcel;
            }

            throw new ArgumentOutOfRangeException(nameof(mailType), mailType, "Unsupported mail type");
        }
    }
}
