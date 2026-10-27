using UnityEngine;
using TMPro;

public class questionari : MonoBehaviour
{
    //EN PROGRÉS: Encara falta per implementar la lógia de premer cada botó i que comprovi si es correcte o no.


    public int maxTries = 3; // El màxim d'intents que es poden fer abans de reiniciar-se el questionari

    int currentQuestion = 1; // La pregunta actual

    int correctAnswer = 0; // El numero de cada resposta correcta (de l'1 al 3) cada numero correspon a cada botó, i el valor de la variable canvia segons la pregunta

    public TextMeshProUGUI questionText; // El text on apareixerà cada pregunta

    public GameObject Button1; // Un des botóns del questionari
    public GameObject Button2; // Un des botóns del questionari
    public GameObject Button3; // Un des botóns del questionari

    string question1 = "Quins sensors hi ha?"; // El text de la pregunta 1
    string question2 = "On es troben els personatges al principi?"; // El text de la pregunta 2
    string question3 = "On se situa l'Anna?"; // El text de la pregunta 3
    string question4 = "Per a què serveix l'AIS?"; // El text de la pregunta 4
    string question5 = "Quins contaminants té un remolcador?"; // El text de la pregunta 5


    // Start
    void Start()
    {
        QuestionCheck();
    }

    // Update
    void Update()
    {
        
    }

    void QuestionCheck() // Assigna cada pregunta amb el seu text
    {
        if (currentQuestion == 1)
        {
            questionText.text = question1; // Text de la pregunta
            correctAnswer = 1; // Resposta correcta de la pregunta
        }
        else if (currentQuestion == 2)
        {
            questionText.text = question2;
            correctAnswer = 2;
        }
        else if (currentQuestion == 3)
        {
            questionText.text = question3;
            correctAnswer = 3;
        }
        else if (currentQuestion == 4)
        {
            questionText.text = question4;
            correctAnswer = 3;
        }
        else if (currentQuestion == 5)
        {
            questionText.text = question5;
            correctAnswer = 3;
        }
    }

    void NextQuestion() // Passa a la seguent pregunta
    {
        currentQuestion++;

        QuestionCheck();
    }
}
