using UnityEngine;
using TMPro;

// DESCRIPCIÓ: Aquest script s'encarrega de la part de les preguntes del trencaclosques 6
// FUNCIONAMENT: Aquest script es troba al GameManager

public class questionari : MonoBehaviour
{

    public int maxTries = 3; // El màxim d'intents que es poden fer abans de reiniciar-se el questionari
    public int currentTry = 0; // Quantes vegades has fallat

    int currentQuestion = 1; // La pregunta actual

    int correctAnswer = 0; // El numero de cada resposta correcta (de l'1 al 3) cada numero correspon a cada botó, i el valor de la variable canvia segons la pregunta

    public CanviarEscena canviarEscena; // Referencia a l'script CanviarEscena per canviar d'escena

    public TextMeshProUGUI questionText; // El text on apareixerà cada pregunta

    public TextMeshProUGUI answer1Text; // El text on apareixerà la resposta 1
    public TextMeshProUGUI answer2Text; // El text on apareixerà la resposta 2
    public TextMeshProUGUI answer3Text; // El text on apareixerà la resposta 3

    public TextMeshProUGUI correctText; // El text on apareixeran les respostes correctes que portes
    public TextMeshProUGUI triesText; // El text on apareixeran els intents que portes


    public GameObject Button1; // Un des botóns del questionari
    public GameObject Button2; // Un des botóns del questionari
    public GameObject Button3; // Un des botóns del questionari


    // Preguntes

    string question1 = "Quins sensors hi ha?"; // El text de la pregunta 1
    string question2 = "On es troben els personatges al principi?"; // El text de la pregunta 2
    string question3 = "On se situa l'Anna?"; // El text de la pregunta 3
    string question4 = "Per a què serveix l'AIS?"; // El text de la pregunta 4
    string question5 = "Quins contaminants té un remolcador?"; // El text de la pregunta 5


    // Respostes pregunta 1;

    string q1_Answer1 = "A) Cabalímetre, AIS i Test Marítim.";
    string q1_Answer2 = "B) Testo i sensor de fum.";
    string q1_Answer3 = "C) Actuadors, AIS i cabalímetre.";

    // Respostes pregunta 2;

    string q2_Answer1 = "A) Al despatx d'una escola.";
    string q2_Answer2 = "B) Al despatx de la UPC.";
    string q2_Answer3 = "C) A la pissarra.";

    // Respostes pregunta 3;

    string q3_Answer1 = "A) Al Port.";
    string q3_Answer2 = "B) A Solsona.";
    string q3_Answer3 = "C) A Barcelona.";

    // Respostes pregunta 4;

    string q4_Answer1 = "A) Serveix per localitzar sensors.";
    string q4_Answer2 = "B) Serveix per veure els gasos.";
    string q4_Answer3 = "C) Serveix per localitzar vaixells.";

    // Respostes pregunta 5;

    string q5_Answer1 = "A) Sofre i oxigen.";
    string q5_Answer2 = "B) Sofre, diòxid de carboni i monòxid.";
    string q5_Answer3 = "C) Diòxid de carboni i monòxid de carboni (Sofre no, perquè el Mediterrani és zona segura).";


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
            answer1Text.text = q1_Answer1;
            answer2Text.text = q1_Answer2;
            answer3Text.text = q1_Answer3;
            correctAnswer = 1; // Resposta correcta de la pregunta
        }
        else if (currentQuestion == 2)
        {
            questionText.text = question2;
            answer1Text.text = q2_Answer1;
            answer2Text.text = q2_Answer2;
            answer3Text.text = q2_Answer3;
            correctAnswer = 2;
        }
        else if (currentQuestion == 3)
        {
            questionText.text = question3;
            answer1Text.text = q3_Answer1;
            answer2Text.text = q3_Answer2;
            answer3Text.text = q3_Answer3;
            correctAnswer = 3;
        }
        else if (currentQuestion == 4)
        {
            questionText.text = question4;
            answer1Text.text = q4_Answer1;
            answer2Text.text = q4_Answer2;
            answer3Text.text = q4_Answer3;
            correctAnswer = 3;
        }
        else if (currentQuestion == 5)
        {
            questionText.text = question5;
            answer1Text.text = q5_Answer1;
            answer2Text.text = q5_Answer2;
            answer3Text.text = q5_Answer3;
            correctAnswer = 3;
        }
    }

    void NextQuestion() // Passa a la seguent pregunta
    {
        correctText.text = (currentQuestion).ToString(); // Actualitzar el text de les preguntes acertades
        currentQuestion++;

        if (currentQuestion > 5)
        {
            Win();
            return;
        }

        QuestionCheck();

    }

    void Incorrect() // Quan falles la pregunta
    {
        currentTry++;
        triesText.text = (currentTry).ToString();

        if (currentTry == maxTries)
        {
            GameOver();
        }
    }

    public void CheckAnswer(int answer) // Comprova si la resposta es correcta al clicar un botó
    {
        if (answer == correctAnswer)
        {
            NextQuestion();
            Debug.Log("Resposta correta");
        }
        else
        {
            Incorrect();
            Debug.Log("Resposta Incorreta");
        }
    }

    void GameOver() // Logica del que passa quan perds
    {
        currentQuestion = 1;
        currentTry = 0;
        Debug.Log("Has perdut");
        QuestionCheck();
    }
    void Win() // Logica del que passa quan guanyes
    {
        Debug.Log("Has guanyat");
        canviarEscena.ChangeScene();
    }
}
