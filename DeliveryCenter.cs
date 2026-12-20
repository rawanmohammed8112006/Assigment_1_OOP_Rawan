namespace SmartDeliverySystem
{
    public struct DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
            _count = 0;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
            {
                _shipments = new Shipment[10];
                _count = 0;
            }

            if (_count >= _shipments.Length)
            {
                return false;
            }

            _shipments[_count] = shipment;
            _count++;
            return true;
        }
    }
}

