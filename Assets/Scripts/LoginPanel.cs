using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//登录注册方法
public class LoginPanel : MonoBehaviour
{
    public InputField _account;

    public InputField _password;

    public Button _loginBtn;

    public Button _registerBtn;

    public Text admireText;


    private void Start()
    {
        admireText.text = "";

        _loginBtn.onClick.AddListener(() =>
        {
            Login();
        });

        _registerBtn.onClick.AddListener(() =>
        {
            Register();
        });
    }

    //登录方法
    private void Login()
    {
        var inputAccount = _account.text;
        var inputPassword = _password.text;

        if (inputAccount == "" || inputPassword == "")
        {
            admireText.text = "账号或密码不能为空";
            return;
        }

        var password = PlayerPrefs.GetString(inputAccount);
        if(password == null)
        {
            admireText.text = "账号不存在，请注册";
            return;
        }

        if(password != inputPassword)
        {
            admireText.text = "账号不存在或密码错误";
            return;
        }

        if(password == inputPassword)
        {
            admireText.text = "登录成功";
            SceneManager.LoadScene("Game");
        }
        
    }

    //注册方法
    private void Register()
    {
        var inputAccount = _account.text;
        var inputPassword = _password.text;

        if (inputAccount == "" || inputPassword == "")
        {
            admireText.text = "账号或密码不能为空";
            return;
        }

        var password = PlayerPrefs.GetString(inputAccount);
        if(password != "")
        {
            admireText.text = "该账号已被注册";
            return;
        }

        PlayerPrefs.SetString(inputAccount, inputPassword);
        admireText.text = "注册成功，请登录";
    }
}
