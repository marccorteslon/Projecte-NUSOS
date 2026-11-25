
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LanguageSelector : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown languageDropdown;

    private List<Locale> dropdownLocales = new List<Locale>();

    private IEnumerator Start()
    {
        // Esperem que el sistema de localització estigui inicialitzat
        yield return LocalizationSettings.InitializationOperation;

        // Recuperem l'idioma que s'havia desat anteriorment
        string savedCode = PlayerPrefs.GetString("GameLanguage", "");
        Locale savedLocale = FindLocale(savedCode);

        if (savedLocale != null)
        {
            LocalizationSettings.SelectedLocale = savedLocale;
        }

        List<TMP_Dropdown.OptionData> options =
            new List<TMP_Dropdown.OptionData>();

        // Afegim els tres idiomes disponibles
        AddLocale("Català", "ca", options);
        AddLocale("English", "en", options);
        AddLocale("Español", "es", options);

        // Configurem el desplegable
        languageDropdown.ClearOptions();
        languageDropdown.AddOptions(options);

        if (dropdownLocales.Count == 0)
        {
            Debug.LogError("No s'han trobat idiomes a Localization.");
            yield break;
        }

        // Marquem l'idioma que està seleccionat actualment
        int selectedIndex = dropdownLocales.IndexOf(
            LocalizationSettings.SelectedLocale
        );

        if (selectedIndex < 0)
        {
            selectedIndex = 0;
            LocalizationSettings.SelectedLocale = dropdownLocales[0];
        }

        languageDropdown.SetValueWithoutNotify(selectedIndex);
        languageDropdown.RefreshShownValue();

        // Escoltem els canvis que es fan al desplegable
        languageDropdown.onValueChanged.AddListener(ChangeLanguage);
    }

    private void AddLocale(
        string languageName,
        string languageCode,
        List<TMP_Dropdown.OptionData> options)
    {
        Locale locale = FindLocale(languageCode);

        if (locale == null)
        {
            Debug.LogWarning("No s'ha trobat l'idioma: " + languageCode);
            return;
        }

        dropdownLocales.Add(locale);
        options.Add(new TMP_Dropdown.OptionData(languageName));
    }

    private Locale FindLocale(string code)
    {
        if (string.IsNullOrEmpty(code))
            return null;

        var locales = LocalizationSettings.AvailableLocales.Locales;

        // Primer busquem una coincidència exacta
        foreach (Locale locale in locales)
        {
            if (string.Equals(
                locale.Identifier.Code,
                code,
                StringComparison.OrdinalIgnoreCase))
            {
                return locale;
            }
        }

        // Si té una variant regional, busquem pel codi de l'idioma
        foreach (Locale locale in locales)
        {
            if (locale.Identifier.Code.StartsWith(
                code + "-",
                StringComparison.OrdinalIgnoreCase))
            {
                return locale;
            }
        }

        return null;
    }

    private void ChangeLanguage(int index)
    {
        if (index < 0 || index >= dropdownLocales.Count)
            return;

        Locale selectedLocale = dropdownLocales[index];

        // Canviem l'idioma actiu del joc
        LocalizationSettings.SelectedLocale = selectedLocale;

        // Desem l'idioma seleccionat per a la propera partida
        PlayerPrefs.SetString(
            "GameLanguage",
            selectedLocale.Identifier.Code
        );

        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (languageDropdown != null)
        {
            languageDropdown.onValueChanged.RemoveListener(ChangeLanguage);
        }
    }
}
