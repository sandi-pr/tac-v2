using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Data.DTO.Mobile
{
    public class MobileAction
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public Types Type {get;set;}      
        public string Payload { get; set; }

        public T GetPayload<T>()
        {
            return JsonConvert.DeserializeObject<T>(Payload);
        }

        public class CallbackWrapper
        {
            public string Response { get; set; }
        }

        public class CallbackModel
        {
            public string Id { get; set; }
            public string Type { get; set; }
            public string Payload { get; set; }

            public string Encode()
            {
                string base64Decoded = JsonConvert.SerializeObject(this);
                string base64Encoded;
                byte[] data = System.Text.ASCIIEncoding.ASCII.GetBytes(base64Decoded);
                base64Encoded = System.Convert.ToBase64String(data);
                var crypt = Encryption.Encrypt(base64Encoded);
                return crypt;
            }

            public static CallbackModel Decode(string encoded)
            {
                var crypt = Encryption.Decrypt(encoded);
                var bytes = System.Convert.FromBase64String(crypt);
                var json = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
                return JsonConvert.DeserializeObject<CallbackModel>(json);
            }

            public static CallbackModel Create(string id, object response)
            {
                return new CallbackModel()
                {
                    Id = id,
                    Payload = JsonConvert.SerializeObject(response),
                    Type = response.GetType().AssemblyQualifiedName
                };
            }
        }

        public enum Types
        {
            Alert,
            Dialogue,
            InputDialogue,
            SelectionSheet,
            PushNavigation,
            PopNavigation,
            OpenUrl,
            UpdateSettings,
            Logout,
            Screenshot,
            Login,
            ClearLog,
            RequestLog,
            RequestPermission,
            KillApp,
            RequestPhoto,
            GetDataFolderFile,
            GetDataFolderListing
        }

        public string Encode()
        {
            string base64Decoded = JsonConvert.SerializeObject(this);
            string base64Encoded;
            byte[] data = System.Text.ASCIIEncoding.ASCII.GetBytes(base64Decoded);
            base64Encoded = System.Convert.ToBase64String(data);
            var crypt = Encryption.Encrypt(base64Encoded);
            return crypt;
        }

        public static MobileAction Decode(string encoded)
        {
            var crypt = Encryption.Decrypt(encoded);
            var bytes = System.Convert.FromBase64String(crypt);
            var json = System.Text.ASCIIEncoding.ASCII.GetString(bytes);
            return JsonConvert.DeserializeObject<MobileAction>(json);
        }
        public class Actions
        {
            public class Alert : Actions
            {
                public string Title { get; set; }
                public string Message { get; set; }
                public string Button { get; set; }

                public static MobileAction Create(string title, string message, string button)
                {
                    return new MobileAction()
                    {
                        Type = Types.Alert,
                        Payload = JsonConvert.SerializeObject(new Alert()
                        {
                            Button = button,
                            Message = message,
                            Title = title
                        })
                    };
                }
            }

            public class UpdateSettings : Actions
            {
                public MobileSettings Settings { get; set; }

                public static MobileAction Create(MobileSettings settings)
                {
                    return new MobileAction()
                    {
                        Type = Types.UpdateSettings,
                        Payload = JsonConvert.SerializeObject(new UpdateSettings()
                        {
                            Settings = settings
                        })
                    };
                }
            }


            public class RequestPhoto : Actions
            {
                public MobileSettings Settings { get; set; }

                public static MobileAction Create(MobileSettings settings)
                {
                    return new MobileAction()
                    {
                        Type = Types.RequestPhoto,
                        Payload = JsonConvert.SerializeObject(new RequestPhoto()
                        {
                            Settings = settings
                        })
                    };
                }
            }


            public class GetDataFolderListing : Actions
            {

                public static MobileAction Create()
                {
                    return new MobileAction()
                    {
                        Type = Types.GetDataFolderListing,
                        Payload = JsonConvert.SerializeObject(new GetDataFolderListing()
                        {
                           
                        })
                    };
                }
            }


            public class GetDataFolderFile : Actions
            {
                public string Path { get; set; }

                public static MobileAction Create(string path)
                {
                    return new MobileAction()
                    {
                        Type = Types.GetDataFolderFile,
                        Payload = JsonConvert.SerializeObject(new GetDataFolderFile()
                        {
                            Path = path
                        })
                    };
                }
            }

            public class Logout : Actions
            {
                public bool Warn { get; set; }
                public string Title { get; set; }
                public string Message { get; set; }
                public string Button { get; set; }

                public static MobileAction Create(bool warn, string title, string message, string button = "Logout")
                {
                    return new MobileAction()
                    {
                        Type = Types.Logout,
                        Payload = JsonConvert.SerializeObject(new Logout()
                        {
                            Title = title,
                            Message = message,
                             Button = button, Warn = warn,
                        })
                    };
                }
            }


            public class Screenshot : Actions
            {
                public Qualities Quality { get; set; }
                public enum Qualities
                {
                    Original,
                    Half,
                    Quarter
                }
                public static MobileAction Create(Qualities qual = Qualities.Original)
                {
                    return new MobileAction()
                    {
                        Type = Types.Screenshot,
                        Payload = JsonConvert.SerializeObject(new Screenshot()
                        {
                            Quality = qual
                        })
                    };
                }
            }

            public class Login : Actions
            {
                public string Username { get; set; }
                public string Password { get; set; }

                public static MobileAction Create(string username, string password)
                {
                    return new MobileAction()
                    {
                        Type = Types.Login,
                        Payload = JsonConvert.SerializeObject(new Login()
                        {
                            Username = username,
                            Password = password
                        })
                    };
                }
            }

            public class ClearLog : Actions
            {
                public static MobileAction Create()
                {
                    return new MobileAction()
                    {
                        Type = Types.ClearLog,
                        Payload = JsonConvert.SerializeObject(new ClearLog()
                        {

                        })
                    };
                }
            }

            public class RequestLog : Actions
            {
                public int MaxLines { get; set; }
                public bool ClearAfter { get; set; }
                public static MobileAction Create(bool clearAfter, int maxLines = -1)
                {
                    return new MobileAction()
                    {
                        Type = Types.RequestLog,
                        Payload = JsonConvert.SerializeObject(new RequestLog()
                        {
                            MaxLines = maxLines,
                            ClearAfter = clearAfter
                        })
                    };
                }
            }

            public class RequestPermission : Actions
            {
                public MobilePermissionTypes Permission { get; set; }
                public bool Ask { get; set; }
                public string Title { get; set; }
                public string Message { get; set; }
                public string Confirm { get; set; }
                public string Cancel { get; set; }

                public static MobileAction Create(MobilePermissionTypes perm, bool ask, string title, string message, string confirm, string cancel)
                {
                    return new MobileAction()
                    {
                        Type = Types.RequestPermission,
                        Payload = JsonConvert.SerializeObject(new RequestPermission()
                        {
                            Permission = perm,
                            Ask = ask,
                             Cancel = cancel,
                              Confirm = confirm,
                               Message = message,
                                Title = title
                        })
                    };
                }
            }

            public class KillApp : Actions
            {

                public bool Warn { get; set; }
                public string Title { get; set; }
                public string Message { get; set; }
                public string Button { get; set; }
                public static MobileAction Create(bool warn = false, string title = null, string message = null, string button = "Close")
                {
                    return new MobileAction()
                    {
                        Type = Types.KillApp,
                        Payload = JsonConvert.SerializeObject(new KillApp()
                        {
                            Warn = warn,
                            Title = title,
                            Message = message,
                             Button = button
                        })
                    };
                }
            }

            public class Dialogue : Actions
            {
                public string Title { get; set; }
                public string Message { get; set; }
                public string Accept { get; set; }
                public string Reject { get; set; }
                public static MobileAction Create(string title, string message, string accept, string reject)
                {
                    return new MobileAction()
                    {
                        Type = Types.Dialogue,
                        Payload = JsonConvert.SerializeObject(new Dialogue()
                        {
                            Accept = accept,
                            Reject = reject,
                            Message = message,
                            Title = title
                        })
                    };
                }
            }


            public class OpenUrl : Actions
            {
                public string Title { get; set; }
                public string Message { get; set; }
                public string Accept { get; set; }
                public string Reject { get; set; }
                public bool Ask { get; set; }
                public bool Tell { get; set; }
                public string Url { get; set; }
                public bool UseWebView { get; set; }
                public static MobileAction Create(string url, bool ask, bool userWebView = false, string title = null, string message = null, string accept = null, string reject = null)
                {
                    return new MobileAction()
                    {
                        Type = Types.OpenUrl,
                        Payload = JsonConvert.SerializeObject(new OpenUrl()
                        {
                            Accept = accept,
                            Reject = reject,
                            Message = message,
                            Title = title,
                            Url = url,
                            Ask = ask
                        })
                    };
                }
            }

            public class InputDialogue : Actions
            {
                public string Title { get; set; }
                public string Message { get; set; }
                public string Accept { get; set; }
                public string Reject { get; set; }
                public string Placeholder { get; set; }
                public string InitialValue { get; set; }
                public int MaxLength { get; set; }

                public Keyboards Keyboard { get; set; }

                public enum Keyboards
                {
                    Plain,
                    Chat,
                    Default,
                    Email,
                    Numeric,
                    Telephone,
                    Text,
                    Url
                }

                public class Response
                {
                    public bool Accepted { get; set; }
                    public string Value { get; set; }
                }

                public static MobileAction Create(string title, string message, string accept, string reject, string placeholder, Keyboards keyboard, string initialValue = null, int maxLength = -1)
                {
                    return new MobileAction()
                    {
                        Type = Types.InputDialogue,
                        Payload = JsonConvert.SerializeObject(new InputDialogue()
                        {
                            Accept = accept,
                            Reject = reject,
                            Message = message,
                            Title = title,
                            InitialValue = initialValue,
                            MaxLength = maxLength,
                            Placeholder = placeholder,
                            Keyboard = keyboard,
                        })
                    };
                }
            }

            public class SelectionSheet : Actions
            {
                public string Title { get; set; }
                public List<string> Buttons { get; set; } = new List<string>();
                public string Cancel { get; set; }

                public class Response
                {
                    public bool Cancelled { get; set; }
                    public string Value { get; set; }
                }

                public static MobileAction Create(string title, List<string> buttons, string cancel)
                {
                    return new MobileAction()
                    {
                        Type = Types.SelectionSheet,
                        Payload = JsonConvert.SerializeObject(new SelectionSheet()
                        {
                            Cancel = cancel,
                            Buttons = buttons,
                            Title = title
                        })
                    };
                }
            }

            public class PushNavigation : Actions
            {
                public bool Modal { get; set; }
                public string PageType { get; set; }

                public static MobileAction Create(string assemblyQualifiedName, bool modal = false)
                {
                    return new MobileAction()
                    {
                        Type = Types.PushNavigation,
                        Payload = JsonConvert.SerializeObject(new PushNavigation()
                        {
                            Modal = modal,
                            PageType = assemblyQualifiedName
                        })
                    };
                }
            }

            public class PopNavigation : Actions
            {
                public bool ToRoot { get; set; }
                public bool Modal { get; set; }

                public static MobileAction Create(bool toroot, bool modal = false)
                {
                    return new MobileAction()
                    {
                        Type = Types.PopNavigation,
                        Payload = JsonConvert.SerializeObject(new PopNavigation()
                        {
                             
                        })
                    };
                }
            }
        }
    }

}
