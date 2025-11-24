using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LLMUnity;

public class LLMUIController : MonoBehaviour
{
    public LLMCharacter llmCharacter;   // Ссылка на персонажа LLM
    public TMP_InputField inputField;   // Поле ввода игрока
    public TMP_Text chatOutput;         // Поле для вывода чата
    public Button sendButton;           // Кнопка отправки

    public DialogueManager dialogueManager;

    public GameObject PanelUI;

    private string fullChatHistory = ""; // Для хранения всей истории

    void Start()
    {
        if(sendButton != null)
            sendButton.onClick.AddListener(OnSendClicked);
    }

    public void OnSendClicked()
    {
        string playerMessage = inputField.text;
        if(string.IsNullOrEmpty(playerMessage)) return;

        // Добавляем сообщение игрока в историю
        fullChatHistory += $"Player: {playerMessage}\n";

        // Очищаем поле ввода
        inputField.text = "";

        // Отправляем запрос LLM
        _ = llmCharacter.Chat(playerMessage, HandleReply, ReplyCompleted);
    }

    // Каждая порция ответа приходит сюда
    void HandleReply(string reply)
    {
        // В UI показываем только последнюю порцию
        chatOutput.text = reply;

        // В историю добавляем ответ LLM для отладки
        fullChatHistory += $"LLM: {reply}\n";

        // Для консоли тоже выводим
        Debug.Log($"LLM reply chunk: {reply}");
    }

    // Когда генерация ответа завершена
    void ReplyCompleted()
    {
        Debug.Log("LLM полностью ответила");
        // Можно здесь что-то делать после окончания генерации
    }


    public void OpenX()
    {
        Debug.Log("Trying to hide UI");
        if(PanelUI.activeSelf == false)
        {
            PanelUI.SetActive(true);
        }
        else PanelUI.SetActive(true);
        
    }



}
