using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    //public int startNumber = 8;
    // public int targetNumber = 5;

    private int startNumber;
    private int targetNumber;
    private int operand;  //işlemdeki ikinci sayı
    private bool isSubtraction;  //çıkarma mı toplama mı 

    private int currentNumber;

    public TMP_Text questionText;
    public TMP_Text currentNumberText;
    public TMP_Text timerText;
    public GameObject restartButton;

    public GameObject appleGreenPrefab; //rastgele elma oluşsun diye
    public GameObject appleRedPrefab;  //rastgele elma oluşsun diye 

    public float timeLimit = 60f;
    private float currentTime;
    private bool gameOver = false;
    private bool warningPlayed = false; //10 sn kala uyarı!

    private int totalApples = 0;
    private int collectedApples = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        GenerateQuestion();
        currentNumber = startNumber;
        currentTime = timeLimit;
        restartButton.SetActive(false);

        // Sahnedeki toplam elma sayısını say
        // totalApples = FindObjectsOfType<Apple>().Length;
        //  UpdateUI();

        AppleSpawner spawner = GetComponent<AppleSpawner>();
        if (spawner != null)
        //  spawner.SpawnApples(operand + 2, operand); // yeşil fazla, kırmızı operand kadar
        {
            if (isSubtraction)
                spawner.SpawnApples(3, operand + 2); // çıkarma: az yeşil, fazla kırmızı
            else
                spawner.SpawnApples(operand + 2, 3); // toplama: fazla yeşil, az kırmızı
        }

        totalApples = FindObjectsOfType<Apple>().Length;
        UpdateUI();
    }
    void GenerateQuestion()
    {
        isSubtraction = Random.Range(0, 2) == 0;

        if (isSubtraction)
        {
            startNumber = Random.Range(5, 15);
            operand = Random.Range(1, startNumber);
            targetNumber = startNumber - operand;
            questionText.text = startNumber + " - " + operand + " = ?";
        }
        else
        {
            startNumber = Random.Range(1, 10);
            operand = Random.Range(1, 10);
            targetNumber = startNumber + operand;
            questionText.text = startNumber + " + " + operand + " = ?";
        }
    }



    void Update()
    {
        if (gameOver) return;

        currentTime -= Time.deltaTime;
        currentTime = Mathf.Max(0, currentTime); // 0'ın altına düşmesin

        // Geri sayım
       
        int timeLeft = Mathf.CeilToInt(currentTime);
        timerText.text = "Süre: " + timeLeft;

        
        // 10 saniye kala kırmızı yap
        if (timeLeft <= 10)
            timerText.color = Color.red;
        else
            timerText.color = Color.white;

        // 10 saniye kala uyarı sesi
        if (timeLeft <= 10 && !warningPlayed)
        {
            warningPlayed = true;
            AudioManager.instance.PlayWarning();
        }

        if (currentTime <= 0)
        {
            GameFail();
        }
    }

    public void CollectApple(bool isPositive)
    {
        if (gameOver) return;

        if (isPositive)
            currentNumber += 1;
        else
            currentNumber -= 1;

        collectedApples++;
        UpdateUI();
        CheckAnswer();

        // Tüm elmalar toplandı ama yanlış
        if (collectedApples >= totalApples && currentNumber != targetNumber)
        {
            GameFail();
        }
    }

    void UpdateUI()
    {
        currentNumberText.text = "Sayı: " + currentNumber;
    }

    void CheckAnswer()
    {
        if (currentNumber == targetNumber)
        {
            questionText.text = "Tebrikler!";
            gameOver = true;
            restartButton.SetActive(true);
            AudioManager.instance.PlayCorrect();
            PlayerController player = FindObjectOfType<PlayerController>();
           
            if (player != null)
                player.enabled = false; //playercontroller scriptini deaktif eder
        }
    }

    void GameFail()
    {
        gameOver = true;
        questionText.text = "Tekrar Dene!";
        restartButton.SetActive(true);
        AudioManager.instance.PlayWrong();

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
            player.enabled = false;   //playercontroller scriptini deaktif eder
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}