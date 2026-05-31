using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TcpChat
{
    public class ServerObject
    {
        static TcpListener tcpListener; // сервер для прослуховування
        List<ClientObject> clients = new List<ClientObject>(); // всі підключення
        Action<string> logAction; // для виводу в форму замість Console

        public ServerObject(Action<string> log)
        {
            logAction = log;
        }

        // вивід повідомлення в текстове поле форми
        public void Log(string message)
        {
            logAction?.Invoke(message);
        }

        protected internal void AddConnection(ClientObject clientObject)
        {
            clients.Add(clientObject);
        }

        protected internal void RemoveConnection(string id)
        {
            // отримуємо за id закрите підключення
            ClientObject client = clients.FirstOrDefault(c => c.Id == id);
            if (client != null)
                clients.Remove(client);
        }

        // прослуховування вхідних підключень
        protected internal void Listen(int port)
        {
            try
            {
                tcpListener = new TcpListener(IPAddress.Any, port);
                tcpListener.Start();
                Log("Сервер запущено. Очікування підключень...");
                while (true)
                {
                    TcpClient tcpClient = tcpListener.AcceptTcpClient();
                    ClientObject clientObject = new ClientObject(tcpClient, this);
                    Thread clientThread = new Thread(new ThreadStart(clientObject.Process));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
            }
            catch (Exception ex)
            {
                Log(ex.Message);
                Disconnect();
            }
        }

        // трансляція повідомлення підключеним клієнтам
        protected internal void BroadcastMessage(string message, string id)
        {
            byte[] data = Encoding.Unicode.GetBytes(message);
            for (int i = 0; i < clients.Count; i++)
            {
                if (clients[i].Id != id) // якщо id клієнта не рівний id відправника
                {
                    clients[i].Stream.Write(data, 0, data.Length); // передача даних
                }
            }
        }

        // відключення всіх клієнтів
        protected internal void Disconnect()
        {
            if (tcpListener != null)
                tcpListener.Stop();
            for (int i = 0; i < clients.Count; i++)
                clients[i].Close();
            clients.Clear();
        }
    }
}
