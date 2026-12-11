using System.Collections.Generic;

namespace MouseOrb.Services
{
    public static class TranslationCatalog
    {
        public static readonly Dictionary<string, string> English = EnglishCatalog.GetKeys();
        public static readonly Dictionary<string, string> Arabic = ArabicCatalog.GetKeys();
    }
}
