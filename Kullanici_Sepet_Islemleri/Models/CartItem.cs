
namespace Kullanici_Sepet_Islemleri.Models
{
    public class CartItem
    {
        public Computer Computer { get; set; }
        public int Quantity { get; set; }
        public int Id { get; internal set; }

        internal static object FirstOrDefault(Func<object, bool> value)
        {
            throw new NotImplementedException();
        }
    }
}
