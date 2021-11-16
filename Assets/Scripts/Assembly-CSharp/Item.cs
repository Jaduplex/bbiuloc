using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//im too stupid to add this please ben or steve add this
public class Item : MonoBehaviour
{
    public ItemType itemType = ItemType.NOTHING;
    public GameControllerScript gc;
    public Texture[] hudSprites;
    public Texture2D[] overworldSprites;
    public SpriteRenderer overworldSprite;
    public bool isOverworld = false;

    // Start is called before the first frame update
    void Start()
    {
        hudSprites = gc.itemTextures;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateAssets()
    {
        switch (itemType)
        {
            case ItemType.BSODA:
                if(isOverworld)
                {

                }
                break;
        }
    }

    public void OnUse()
    {
        switch(itemType)
        {
            case ItemType.BSODA:
                UnityEngine.Object.Instantiate<GameObject>(gc.bsodaSpray, gc.playerTransform.position, gc.cameraTransform.rotation); //Clone the BSODA Spray object
                gc.ResetItem(); //Remove the item
                gc.player.ResetGuilt("drink", 1f); // Makes the player guilty for drinking
                gc.playThroughAudioDevice(gc.aud_Soda); // Play the spray sound
                break;
            case ItemType.ZESTY:
                gc.player.stamina = gc.player.maxStamina * 2f;
                gc.ResetItem(); //Remove the item
                break;
            case ItemType.LOCK:
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit raycastHit;
                if (Physics.Raycast(ray, out raycastHit) && (raycastHit.collider.tag == "SwingingDoor" & Vector3.Distance(gc.playerTransform.position, raycastHit.transform.position) <= 10f))
                {
                    raycastHit.collider.gameObject.GetComponent<SwingingDoorScript>().LockDoor(15f); //Lock the door for 15 seconds
                    gc.ResetItem(); //Remove the item
                }
                break;
            case ItemType.KEYS:
                Ray ray2 = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit raycastHit2;
                if (Physics.Raycast(ray2, out raycastHit2) && (raycastHit2.collider.tag == "Door" & Vector3.Distance(gc.playerTransform.position, raycastHit2.transform.position) <= 10f))
                {
                    raycastHit2.collider.gameObject.GetComponent<DoorScript>().UnlockDoor(); //Unlock the door
                    raycastHit2.collider.gameObject.GetComponent<DoorScript>().OpenDoor(); //Open the door
                    gc.ResetItem(); //Remove the item
                }
                break;
            case ItemType.QUARTER:
                Ray ray3 = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit raycastHit3;
                if (Physics.Raycast(ray3, out raycastHit3))
                {
                    if (raycastHit3.collider.name == "BSODAMachine" & Vector3.Distance(gc.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        gc.ResetItem(); //Remove the item 
                        gc.CollectItem(4); //Give BSODA
                    }
                    else if (raycastHit3.collider.name == "ZestyMachine" & Vector3.Distance(gc.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        gc.ResetItem(); //Remove the item
                        gc.CollectItem(1); //Give Zesty Bar
                    }
                    else if (raycastHit3.collider.name == "PayPhone" & Vector3.Distance(gc.playerTransform.position, raycastHit3.transform.position) <= 10f)
                    {
                        raycastHit3.collider.gameObject.GetComponent<TapePlayerScript>().Play(); //Tell the phone to start making the noise
                        gc.ResetItem(); //Remove the item
                    }
                }
                break;
            case ItemType.TAPE:
                Ray ray4 = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit raycastHit4;
                if (Physics.Raycast(ray4, out raycastHit4) && (raycastHit4.collider.name == "TapePlayer" & Vector3.Distance(gc.playerTransform.position, raycastHit4.transform.position) <= 10f))
                {
                    raycastHit4.collider.gameObject.GetComponent<TapePlayerScript>().Play(); //Tell the tape player to start making the noise
                    gc.ResetItem();
                }
                break;
            case ItemType.ALARM:
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(gc.alarmClock, gc.playerTransform.position, gc.cameraTransform.rotation); //Create a clone of the Alarm Clock
                gameObject.GetComponent<AlarmClockScript>().baldi = gc.baldiScrpt; //Set the Alarm Clock's Baldi to the BaldiScript
                gc.ResetItem(); //Remove the item
                break;
            case ItemType.WD:
                Ray ray5 = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit raycastHit5;
                if (Physics.Raycast(ray5, out raycastHit5) && (raycastHit5.collider.tag == "Door" & Vector3.Distance(gc.playerTransform.position, raycastHit5.transform.position) <= 10f))
                {
                    raycastHit5.collider.gameObject.GetComponent<DoorScript>().SilenceDoor(); // Silences the door
                    gc.ResetItem(); //Remove the item
                    gc.playThroughAudioDevice(gc.aud_Spray); // Play the spray sound
                }
                break;
            case ItemType.SCISSORS:
                Ray ray6 = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit raycastHit6;
                if (gc.player.jumpRope)
                {
                    gc.player.DeactivateJumpRope();
                    gc.playtimeScript.Disappoint();
                    gc.ResetItem();
                }
                else if (Physics.Raycast(ray6, out raycastHit6) && raycastHit6.collider.name == "1st Prize")
                {
                    gc.firstPrizeScript.GoCrazy();
                    gc.ResetItem();
                }
                break;
            default:
                break;
        }
    }
}