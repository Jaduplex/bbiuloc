using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class LevelBuilderManager : MonoBehaviour
{
    public static LevelBuilderManager instance;

    public string LevelFileName;

    public List<Tile> tiles;

    public List<GameObject> tileObjects;

    public List<Material> tileMats;

    public List<Vector3> avalibleRotations;

    public int curRot;

    public GameObject selectedOBJ;
    public GameObject player;

    public Vector3 playerPos;
    public Vector3 tutorBaldiPos;

    public bool hasPlayer;
    public bool hasTutorBaldi;

    public int notebooks;

    public GameObject tilePrefab;
    public GameObject playerPrefab;
    public GameObject tutorBaldiPrefab;
    public GameObject notebookPrefab;

    public List<Vector3> notebookPoses;

    public GameControllerScript gameControllerScript;

    public FlyCamera flyCamera;

    public int tileMoveDistance = 1;

    public bool buildMode = true;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
    }

    private void Update()
    {
        if (buildMode)
        {
            if (!flyCamera.focused)
            {
                if (selectedOBJ)
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        selectedOBJ.transform.position += Vector3.up * tileMoveDistance;
                    }
                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        selectedOBJ.transform.position += Vector3.down * tileMoveDistance;
                    }
                    if (Input.GetKeyDown(KeyCode.D))
                    {
                        selectedOBJ.transform.position += Vector3.right * tileMoveDistance;
                    }
                    if (Input.GetKeyDown(KeyCode.A))
                    {
                        selectedOBJ.transform.position += Vector3.left * tileMoveDistance;
                    }
                    if (Input.GetKeyDown(KeyCode.W))
                    {
                        selectedOBJ.transform.position += Vector3.forward * tileMoveDistance;
                    }
                    if (Input.GetKeyDown(KeyCode.S))
                    {
                        selectedOBJ.transform.position += Vector3.back * tileMoveDistance;
                    }
                }
                if (Input.GetMouseButtonDown(1))
                {
                    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(ray, out RaycastHit hit))
                    {
                        if(hit.collider != null)
                        {
                            if(hit.collider.tag == "Tile")
                            {
                                for (int i = 0; i < tiles.ToArray().Length; i++)
                                {
                                    if(tileObjects[i] == hit.collider.gameObject)
                                    {
                                        Destroy(tileObjects[i]);
                                        tileObjects.Remove(tileObjects[i]);
                                        tiles.Remove(tiles[i]);
                                    }
                                }
                            }
                            if (hit.collider.name == "LevelMakerBaldi(Clone)")
                            {
                                Destroy(hit.collider.gameObject);
                                hasTutorBaldi = false;
                            }
                            if(hit.collider.name == "LevelMakerNotebook(Clone)")
                            {
                                for (int i = 0; i < notebookPoses.ToArray().Length; i++)
                                {
                                    if (hit.collider.gameObject.transform.position == notebookPoses[i])
                                    {
                                        notebookPoses.Remove(notebookPoses[i]);
                                        if(notebooks > -1)
                                        {
                                            notebooks--;
                                        }
                                    }
                                }
                                Destroy(hit.collider.gameObject);
                            }
                        }
                    }
                }
                if (Input.GetMouseButtonDown(0))
                {
                    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(ray, out RaycastHit hit))
                    {
                        if(hit.collider.tag == "Tile")
                        {
                            selectedOBJ = hit.collider.gameObject;
                        }
                    }
                }
                if (Input.GetKeyDown(KeyCode.Mouse2))
                {
                    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(ray, out RaycastHit hit))
                    {
                        if (hit.collider.tag == "Tile")
                        {
                            for (int i = 0; i < tiles.ToArray().Length; i++)
                            {
                                if (tileObjects[i] == hit.collider.gameObject)
                                {
                                    BuildTile(tiles[i].tileType, hit.collider.gameObject.transform.position, hit.collider.transform.rotation);
                                }
                            }
                        }
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                if (curRot == 6)
                {
                    curRot = 0;
                }
                else
                {
                    curRot++;
                }
                selectedOBJ.transform.rotation = Quaternion.Euler(avalibleRotations[curRot]);
            }

            if (Input.GetKeyDown(KeyCode.F))
            {
                flyCamera.focused = !flyCamera.focused;
            }

            for (int i = 0; i < tiles.ToArray().Length; i++)
            {
                if (tileObjects[i] == selectedOBJ)
                {
                    tiles[i].tilePosition = selectedOBJ.transform.position;
                    tiles[i].tileRotation = selectedOBJ.transform.rotation;
                }
            }

            if (Input.GetKeyDown(KeyCode.P) & !hasPlayer)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if(Physics.Raycast(ray, out RaycastHit hit))
                {
                    if(hit.collider != null)
                    {
                        GameObject player = Instantiate(playerPrefab);
                        player.transform.position = new Vector3(hit.collider.transform.position.x, 4f, hit.collider.transform.position.z);
                        playerPos = player.transform.position;
                        this.player = player;
                        selectedOBJ = player;
                        hasPlayer = true;
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Alpha1) & !hasTutorBaldi)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) & hit.collider != null)
                {
                    GameObject tutorBaldi = Instantiate(tutorBaldiPrefab);
                    tutorBaldi.transform.position = new Vector3(hit.collider.transform.position.x, 3.93f, hit.collider.transform.position.z);
                    tutorBaldiPos = tutorBaldi.transform.position;
                    hasTutorBaldi = true;
                }
            }
            if (Input.GetKeyDown(KeyCode.N))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit) & hit.collider != null)
                {
                    GameObject newNotebook = Instantiate(notebookPrefab);
                    newNotebook.transform.position = new Vector3(hit.collider.transform.position.x, 3.93f, hit.collider.transform.position.z);
                    notebookPoses.Add(newNotebook.transform.position);
                    notebooks++;
                }
            }
        }
    }

    public void SaveLevel()
    {
        LevelData levelData = new LevelData
        {
            tiles = this.tiles,
            playerPos = this.playerPos,
            hasPlayer = this.hasPlayer,
            hasTutorBaldi = this.hasTutorBaldi,
            tutorBaldiPos = this.tutorBaldiPos,
            notebookPoses = this.notebookPoses,
            notebooks = this.notebooks
        };
        string json = JsonUtility.ToJson(levelData, true);
        if (hasPlayer)
        {
            File.WriteAllText(Application.streamingAssetsPath + "/" + LevelFileName + ".ulf", json);
            Debug.Log("Saved Level");
        }
        else
        {
            Debug.LogError("there is no player!");
        }
    }

    public void LoadLevel(string fileName)
    {
        string filepath = File.ReadAllText(Application.streamingAssetsPath + "/" + fileName + ".ulf");
        LevelData levelData = JsonUtility.FromJson<LevelData>(filepath);

        this.notebookPoses = levelData.notebookPoses;
        this.notebooks = levelData.notebooks;
        this.playerPos = levelData.playerPos;
        this.hasPlayer = levelData.hasPlayer;
        this.hasTutorBaldi = levelData.hasTutorBaldi;
        this.tutorBaldiPos = levelData.tutorBaldiPos;

        for (int i = 0; i < levelData.tiles.ToArray().Length; i++)
        {
            tiles.Add(levelData.tiles[i]);
            GameObject newTileObject = Instantiate(tilePrefab);
            newTileObject.transform.position = levelData.tiles[i].tilePosition;
            newTileObject.transform.rotation = levelData.tiles[i].tileRotation;
            switch ((TileType)tiles[i].tileType)
            {
                case TileType.WALL:
                    newTileObject.GetComponent<Renderer>().material = tileMats[0];
                    break;
                case TileType.FLOOR:
                    newTileObject.GetComponent<Renderer>().material = tileMats[1];
                    break;
                case TileType.CEILING:
                    newTileObject.GetComponent<Renderer>().material = tileMats[2];
                    break;

            }
            newTileObject.tag = "Tile";
            tileObjects.Add(newTileObject);
        }

        for (int i = 0; i < notebooks; i++)
        {
            GameObject newNotebook = Instantiate(notebookPrefab);
            newNotebook.transform.position = notebookPoses[i];
        }

        if (this.hasPlayer)
        {
            GameObject newPlayer = Instantiate(playerPrefab);
            newPlayer.transform.position = this.playerPos;
            this.player = newPlayer;

            if (gameControllerScript)
            {
                gameControllerScript.player = this.player.GetComponent<PlayerScript>();
                gameControllerScript.playerTransform = this.player.transform;
                gameControllerScript.cameraTransform = Camera.main.transform;
            }
        }

        if (hasTutorBaldi)
        {
            GameObject newTutorBaldi = Instantiate(tutorBaldiPrefab);
            newTutorBaldi.transform.position = tutorBaldiPos;
            if (gameControllerScript)
            {
                gameControllerScript.baldiTutor = newTutorBaldi;
                gameControllerScript.tutorBaldi = newTutorBaldi.GetComponent<AudioSource>();
                gameControllerScript.spoopCustomInActiveObject.Add(newTutorBaldi);
            }
        }
    }

    public void BuildTile(int type, Vector3 posOverride, Quaternion rotOverride = default(Quaternion))
    {
        Tile newTile = new Tile();
        newTile.tileType = type;

        GameObject newTileObject = Instantiate(tilePrefab);
        newTileObject.transform.position = posOverride;
        newTileObject.transform.rotation = rotOverride;
        newTile.tilePosition = newTileObject.transform.position;
        newTile.tileRotation = newTileObject.transform.rotation;
        switch ((TileType)newTile.tileType)
        {
            case TileType.WALL:
                newTileObject.GetComponent<Renderer>().material = tileMats[0];
                break;
            case TileType.FLOOR:
                newTileObject.GetComponent<Renderer>().material = tileMats[1];
                break;
            case TileType.CEILING:
                newTileObject.GetComponent<Renderer>().material = tileMats[2];
                break;
        }
        newTileObject.tag = "Tile";
        tileObjects.Add(newTileObject);
        tiles.Add(newTile);

        selectedOBJ = newTileObject;
    }

    public class LevelData
    {
        public List<Tile> tiles;
        public Vector3 playerPos;
        public Vector3 tutorBaldiPos;
        public List<Vector3> notebookPoses;
        public bool hasTutorBaldi;
        public bool hasPlayer;
        public int notebooks;
    }
}
