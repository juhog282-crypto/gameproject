using Microsoft.Unity.VisualStudio.Editor;
using System.Data.SqlTypes;
using System.Runtime.ExceptionServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [Header("UI 요소 - 인스팩터 창에서 연결")]
    public GameObject DialoguePanel;
    public UnityEngine.UI.Image characterImage;
    public TextMeshProUGUI characternameText;
    public TextMeshProUGUI dialogueText;
    public Button nectButton;

    [Header("기본설정")]
    public Sprite defaultCharacterImage;

    [Header("타이핑 효과 설정")]
    public float typingSpeed = 0.05f;
    public bool skipTypingOnClick = true;

    private DialogueDataSO currentDialogue;
    private int currentLineIndex = 0;
    private bool isDialogueActive = false;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    void Start()
    {

    }


    void Update()
    {

    }


    IEnumerator TypeText(string textTOType)
    {
        isTyping = true;
        dialogueText.text = "";


        for (int i = 0; i < textTOType.Length; i++)
        {
            dialogueText.text += textTOType[i];
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
    }

    private void CopleteTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        isTyping = false;

        if (currentDialogue != null && currentDialogueIndex < currentDialogue.dialogueLines.Count)
        {
            dialogueText.text = currentDialogue.dialogueLines[currentLineldex]

         }

    }
    
    void ShowCurrnetLine()
    {  
        if (currentDialogue! = null && currentLineldex < currentDialogue.dialogueLines.Count)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            string currentText = currentDialogue.dialogueLines[currentLinelndex];
            typingCoroutine = StartCOroutine(TypText(currentText));

        


