using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces
{
    public interface IDocumentService
    {
        Task PerformDocumentActionAsync(DocumentData reportData, TaskCompletionSource<bool> previewShownTcs = null);



    }
}
