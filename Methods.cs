using System;
using System.Runtime.InteropServices;

namespace TheElm.UUID {
    public static class Methods {
        public static byte[] ToBigEndian( this Guid guid )
            => guid.ToLittleEndian()
                .SwapEndian();
        
        public static byte[] ToLittleEndian( this Guid guid ) {
            byte[] g = new byte[16];
            MemoryMarshal.TryWrite(g, in guid);
            return g;
        }
        
        public static Guid FromBigEndian( this byte[] bytes )
            => new(bytes.SwapEndian());
        
        public static Guid FromLittleEndian( this byte[] bytes )
            => new(bytes);
        
        private static byte[] SwapEndian( this byte[] bytes ) {
            Methods.Swap(bytes, 0, 3);
            Methods.Swap(bytes, 1, 2);
            Methods.Swap(bytes, 4, 5);
            Methods.Swap(bytes, 6, 7);
            
            return bytes;
        }
        
        private static void Swap( in byte[] array, in int i1, in int i2 ) {
            (array[i1], array[i2]) = (array[i2], array[i1]);
        }
    }
}
