using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;

namespace YuriHelper
{
    public class ClientModel
    {
        //DownLoad
        public List<FileModel> FileList;
        public short CurrentFileIndex = 0;
        //
        public Socket Socket;

        public ClientModel(Socket socket)
        {
            Socket = socket;
            FileList = new List<FileModel>();
        }

        public DownLoadState DownLoadState = DownLoadState.Ready;
    }
}