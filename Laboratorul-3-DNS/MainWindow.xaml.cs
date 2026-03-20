using System;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Input;
using DnsClient;

namespace Laboratorul_3_DNS
{
     public partial class MainWindow : Window
     {
          private IPAddress currentDns = IPAddress.Parse("8.8.8.8");
          private LookupClient dnsClient; // obiectul principal pe care îl folosesc ca să trimit cereri DNS

          public MainWindow()
          {
               InitializeComponent();
               // obiect nou de tip LookupClientOptions, iar currentDns e serverul DNS pe care vreau să îl folosească clientul.
               var options = new LookupClientOptions(currentDns) 
               {
                    Timeout = TimeSpan.FromSeconds(3), // spune cât timp să aștepte răspunsul de la serverul DNS
                    Retries = 0 // spune de câte ori să mai încerce din nou dacă prima cerere eșuează.
               };

               dnsClient = new LookupClient(options);

               DnsLabel.Text = currentDns.ToString();
               WriteLine("App started");
          }

          private void CommandBox_KeyDown(object sender, KeyEventArgs e)
          {
               if (e.Key != Key.Enter) return;

               string cmd = CommandBox.Text.Trim();
               CommandBox.Clear();

               if (string.IsNullOrWhiteSpace(cmd)) return;

               WriteLine("> " + cmd);

               try
               {
                    if (cmd.StartsWith("use dns ", StringComparison.OrdinalIgnoreCase))
                    {
                         UseDns(cmd.Substring(8).Trim());
                         return;
                    }

                    if (cmd.StartsWith("resolve ", StringComparison.OrdinalIgnoreCase))
                    {
                         string value = cmd.Substring(8).Trim();

                         if (IPAddress.TryParse(value, out _))
                              ResolveIp(value);
                         else
                              ResolveDomain(value);

                         return;
                    }

                    WriteLine("Comanda necunoscuta");
               }
               catch (Exception ex)
               {
                    WriteLine("Eroare: " + ex.Message);
               }
          }

          private void UseDns(string ipText)
          {
               if (!IPAddress.TryParse(ipText, out var dns))
               {
                    WriteLine("Adresa DNS este invalida");
                    return;
               }

               try
               {
                    var options = new LookupClientOptions(dns)
                    {
                         Timeout = TimeSpan.FromSeconds(3),
                         Retries = 0
                    };

                    var testClient = new LookupClient(options);

                    testClient.Query("google.com", QueryType.A);

                    currentDns = dns;
                    dnsClient = testClient;

                    DnsLabel.Text = currentDns.ToString();
                    WriteLine("DNS setat la " + currentDns);
               }
               catch
               {
                    WriteLine("Serverul DNS nu raspunde");
               }
          }

          private void ResolveDomain(string domain)
          {
               try
               {
                    WriteLine("Resolve IP-uri pentru domeniul " + domain);

                    var resultA = dnsClient.Query(domain, QueryType.A);
                    var resultAAAA = dnsClient.Query(domain, QueryType.AAAA);

                    bool found = false;

                    var aRecords = resultA.Answers.ARecords().ToList();
                    if (aRecords.Count > 0)
                    {
                         WriteLine("IPv4:");
                         foreach (var record in aRecords)
                         {
                              WriteLine(record.Address.ToString());
                              found = true;
                         }
                    }

                    var aaaaRecords = resultAAAA.Answers.AaaaRecords().ToList();
                    if (aaaaRecords.Count > 0)
                    {
                         WriteLine("IPv6:");
                         foreach (var record in aaaaRecords)
                         {
                              WriteLine(record.Address.ToString());
                              found = true;
                         }
                    }

                    if (!found)
                    {
                         WriteLine("Nu s-au gasit IP-uri pentru domeniul dat");
                    }
               }
               catch
               {
                    WriteLine("Domeniul nu poate fi rezolvat sau serverul DNS nu raspunde");
               }
          }

          private void ResolveIp(string ipText)
          {
               try
               {
                    WriteLine("Resolve domenii pentru IP " + ipText);

                    if (!IPAddress.TryParse(ipText, out var ip))
                    {
                         WriteLine("IP invalid");
                         return;
                    }

                    var result = dnsClient.QueryReverse(ip);
                    var ptrRecords = result.Answers.PtrRecords().ToList();

                    if (ptrRecords.Count == 0)
                    {
                         WriteLine("Nu s-a gasit niciun domeniu pentru IP-ul dat");
                         return;
                    }

                    WriteLine("Domenii gasite: " + ptrRecords.Count);
                    foreach (var record in ptrRecords)
                    {
                         WriteLine(record.PtrDomainName.Value);
                    }
               }
               catch
               {
                    WriteLine("IP-ul nu poate fi rezolvat sau serverul DNS nu raspunde");
               }
          }

          private void WriteLine(string text)
          {
               OutputBox.AppendText(text + Environment.NewLine);
               OutputBox.ScrollToEnd();
          }
     }
}