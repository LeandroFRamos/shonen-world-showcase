using UnityEngine;

namespace ShonenWorld
{
    /// <summary>
    /// Textos EN/PT do protótipo. Poucos textos → tabela no código (mais leve no navegador que o
    /// pacote Localization). Idioma inicial = o salvo, senão o do sistema/navegador.
    /// Troca com a tecla L ou o botão na tela.
    /// </summary>
    public static class Loc
    {
        const string PrefKey = "sw_lang";
        static bool? portuguese;

        public static bool Portuguese
        {
            get
            {
                if (portuguese == null)
                {
                    int saved = PlayerPrefs.GetInt(PrefKey, -1);
                    portuguese = saved >= 0 ? saved == 1 : Application.systemLanguage == SystemLanguage.Portuguese;
                }
                return portuguese.Value;
            }
            set
            {
                portuguese = value;
                PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
            }
        }

        public static void Toggle() => Portuguese = !Portuguese;

        public static string T(string en, string pt) => Portuguese ? pt : en;
    }
}
