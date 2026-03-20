namespace Hnbc.Protocol.SerialCode.DS
{
    public class TCPCommand
    {
        private string _messageType = "1";
        public string MessageType
        {
            get { return _messageType; }
            set { _messageType = value; }
        }
        private Registr _registr = new Registr();
        public Registr Registr
        {
            get { return _registr; }
            set { _registr = value; }
        }
    }
    public class Registr
    {
        public string MachineType { get; set; }
    }
}
