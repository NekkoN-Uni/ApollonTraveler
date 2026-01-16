using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;

public static class Maxi_LanguageController
{
    private static XmlDocument document;
    private static string[] filter = { "languages" }; // filter for node which has languages and texts as childNodes
    //private static readonly LinkedList<string> originalLanguages = new();
    private static readonly Dictionary<string, Dictionary<string, string>> languageTexts = new();
    public static string ActiveLanguage { get; private set; }

    public static void Initialize(string filePath, string activeLanguage = null, string[] filter = null)
    {
        if (filter != null && filter.Length > 0)
            Maxi_LanguageController.filter = filter;

        LoadFile(filePath);

        if (activeLanguage != null && languageTexts.ContainsKey(activeLanguage))
            ActiveLanguage = activeLanguage;
        else
            ActiveLanguage = languageTexts.Keys.First();
    }

    public static void Initialize(TextAsset file, string activeLanguage = null, string[] filter = null)
    {
        if (filter != null && filter.Length > 0)
            Maxi_LanguageController.filter = filter;

        LoadText(file.text);

        if (activeLanguage != null && languageTexts.ContainsKey(activeLanguage))
            ActiveLanguage = activeLanguage;
        else
            ActiveLanguage = languageTexts.Keys.First();
    }

    public static void LoadFile(string filePath)
    {
        document = new XmlDocument();
        document.Load(filePath);
        LoadNodes();
    }

    public static void LoadText(string contents)
    {
        document = new XmlDocument();
        document.LoadXml(contents);
        LoadNodes();
    }

    private static void LoadNodes()
    {
        for (int i = 0; i < document.ChildNodes.Count; i++)
        {
            if (document.ChildNodes[i] is XmlElement node)
            {
                if (filter.Length == 0 || filter.Contains(node.Name))
                    foreach (XmlElement childNode in node.ChildNodes)
                        AddNode(childNode);
            }
        }
    }

    private static void AddNode(XmlElement node)
    {
        Dictionary<string, string> childNodes = new Dictionary<string, string>();
        for (int i = 0; i < node.ChildNodes.Count; i++)
            if (node.ChildNodes[i].Name == "string")
                childNodes.Add(node.ChildNodes[i].Attributes.GetNamedItem("name").Value, node.ChildNodes[i].InnerText);

        //if (!originalLanguages.Contains(node.Name))
        //    originalLanguages.AddLast(node.Name);

        if (!languageTexts.ContainsKey(node.Name))
            languageTexts.Add(node.Name, childNodes);
        else
            languageTexts[node.Name] = childNodes;
    }

    public static string[] GetLanguages()
    {
        //return originalLanguages.ToArray();
        return languageTexts.Keys.ToArray();
    }

    public static bool SetLanguage(string language)
    {
        if (languageTexts.Keys.Contains(language))
        {
            ActiveLanguage = language;
            return true;
        }
        else
            return false;
    }

    public static string GetString(string name, string language = null)
    {
        if (language == null)
            return languageTexts[ActiveLanguage][name];
        else
        {
            if (languageTexts.ContainsKey(language))
                return languageTexts[language][name];
            else
                return null;
        }
    }
}
