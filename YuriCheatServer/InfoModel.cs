using System;
using System.Collections.Generic;
using YuriHelper;

namespace YuriCheatServer
{
    public class InfoModel
    {

        private short _currentNumber = 0;

        public short 当前使用人数
        {
            get { return _currentNumber; }
            set
            {
                _currentNumber = value;
                Console.WriteLine($@"当前使用人数:{当前使用人数}");
            }
        }


        public List<ClientModel> ClientModels;


        public InfoModel()
        {
            ClientModels = new List<ClientModel>();
        }
    }
}