//using UnityEngine;

//public class LevelGenerator : MonoBehaviour
//{
//    [Header("Prefab bloku")]
//    public GameObject blockPrefab;

//    [Header("Plansza")]
//    public int rows = 6;
//    public int columns = 10;
//    public float spacingX = 1.2f; // odstęp między kolumnami
//    public float spacingY = 0.7f; // odstęp między rzędami

//    [Header("Pozycja startowa")]
//    public float startX = -5f; // lewy skraj planszy
//    public float startY = 3f;  // górny skraj planszy

//    // Typy bloków: kolor, HP, punkty
//    public Color[] blockColors = new Color[6];
//    public int[] blockHP = new int[6];
//    public int[] blockPoints = new int[6];

//    void Start()
//    {
//        GenerateLevel();
//    }

//    void GenerateLevel()
//    {
//        for (int r = 0; r < rows; r++)
//        {
//            for (int c = 0; c < columns; c++)
//            {
//                Vector2 position = new Vector2(startX + c * spacingX, startY - r * spacingY);
//                GameObject blockObj = Instantiate(blockPrefab, position, Quaternion.identity);

//                // losowy typ bloku 0-5
//                int type = Random.Range(0, 6);

//                Block blockScript = blockObj.GetComponent<Block>();
//                blockScript.maxHP = blockHP[type];
//                blockScript.points = blockPoints[type];
//                // przypisanie koloru z tablicy, upewniając się że alpha = 1
//                Color chosenColor = blockColors[type];
//                chosenColor.a = 1f; // konieczne, żeby sprite był widoczny
//                blockScript.blockColor = chosenColor;
//            }
//        }
//    }
//}

using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Prefab bloku")]
    public GameObject blockPrefab;

    [Header("Plansza")]
    public int rows = 6;
    public int columns = 10;
    public float spacingX = 1.2f; // odstęp między kolumnami
    public float spacingY = 0.7f; // odstęp między rzędami

    [Header("Pozycja startowa")]
    public float startX = -5f; // lewy skraj planszy
    public float startY = 3f;  // górny skraj planszy

    [Header("Typy bloków")]
    public Color[] blockColors = new Color[6];
    public int[] blockHP = new int[6];
    public int[] blockPoints = new int[6];

    [Header("Poziom gry")]
    public int levelNumber = 1; // numer aktualnego poziomu

    void Start()
    {
        GenerateLevel();
    }

    void GenerateLevel()
    {
        for (int r = 0; r < rows; r++)
        {
            //// Prosty wzór: rząd w jednym kolorze
            //Color rowColor = blockColors[Random.Range(0, blockColors.Length)];
            //rowColor.a = 1f;

            for (int c = 0; c < columns; c++)
            {
                Vector2 position = new Vector2(startX + c * spacingX, startY - r * spacingY);
                GameObject blockObj = Instantiate(blockPrefab, position, Quaternion.identity);
                Block blockScript = blockObj.GetComponent<Block>();

                // Losujemy typ bloku w zależności od poziomu i rzędu (wyższe rzędy = mocniejsze bloki)
                int type = ChooseBlockType(r);

                blockScript.maxHP = blockHP[type];
                blockScript.points = blockPoints[type];

                // Kolor zależy od typu bloku
                Color chosenColor = blockColors[type];
                chosenColor.a = 1f;
                blockScript.blockColor = chosenColor;
            }
        }
    }

    // Funkcja losująca typ bloku zależnie od rzędu i poziomu
    int ChooseBlockType(int row)
    {
        float rowFactor = (float)row / rows; // 0 = dół, 1 = góra
        float totalWeight = 0f;
        float[] weights = new float[blockHP.Length];

        for (int i = 0; i < blockHP.Length; i++)
        {
            // Im wyższy poziom i wyższy rząd, tym większa szansa na mocniejszy blok
            weights[i] = 1f + (levelNumber - 1) * 0.5f + rowFactor * i;
            totalWeight += weights[i];
        }

        float rnd = Random.Range(0f, totalWeight);
        float sum = 0f;
        for (int i = 0; i < weights.Length; i++)
        {
            sum += weights[i];
            if (rnd <= sum)
                return i;
        }

        return 0;
    }
}
