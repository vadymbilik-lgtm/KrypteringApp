using TMPro;
using UnityEngine;

public class KripteringApp : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TMP_InputField outputField;

    public void EncryptText()
    {
        outputField.text = Shift(inputField.text, 3);
    }

    public void DecryptText()
    {
        outputField.text = Shift(inputField.text, -3);
    }

    private static string Shift(string input, int amount)
    {
        char[] characters = input.ToCharArray();

        for (int i = 0; i < characters.Length; i++)
        {
            characters[i] = (char)(characters[i] + amount);
        }

        return new string(characters);
    }
}