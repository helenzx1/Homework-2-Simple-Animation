using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;        // 基础移动速度
    public float boostSpeed = 5f;       // 每次空格增加的速度

    [Header("UI Settings")]
    public TMP_Text messageText;        // 用来显示提示/速度的文字

    [Header("Scene Settings")]
    public string nextSceneName = "Scene2";  // 下一个场景名字（要和场景文件名一致）
    public float triggerX = 10f;              // 触发提示的X坐标

    private bool canSwitchScene = false;     // 是否可以切换场景

    void Update()
    {
        // 玩家移动
        float xMove = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        float yMove = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;

        transform.position += new Vector3(xMove, yMove, 0);

        // 检查位置是否达到触发点
        if (transform.position.x >= triggerX)
        {
            canSwitchScene = true;
            if (messageText != null)
            {
                messageText.text = "Press SPACE to go to the next scene!";
            }
        }

        // 空格键逻辑
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (canSwitchScene)
            {
                // 切换场景
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                // 提升速度
                moveSpeed += boostSpeed;
                if (messageText != null)
                {
                    messageText.text = "Current speed: " + moveSpeed.ToString("F1");
                }
            }
         } 
}
}
