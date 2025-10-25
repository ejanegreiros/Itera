using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Itera.Controllers
{
    public class EduzzController : Controller
    {
        [HttpPost]
        public ActionResult Webhook()
        {
            try
            {
                // Lê o corpo do POST (JSON enviado pela Eduzz)
                string jsonBody = new StreamReader(Request.InputStream).ReadToEnd();

                // Converte para objeto JSON
                var data = JObject.Parse(jsonBody);

                // Exemplo de campos que a Eduzz envia
                string transactionId = data["transaction"]?.ToString();
                string emailCliente = data["customer_email"]?.ToString();
                string nomeCliente = data["customer_name"]?.ToString();
                string status = data["status"]?.ToString();
                string produto = data["product_name"]?.ToString();
                decimal valor = data["value"]?.ToObject<decimal>() ?? 0;

                // Aqui você pode salvar no banco de dados ou em logs
                System.IO.File.AppendAllText(Server.MapPath("~/App_Data/eduzz_log.txt"),
                    $"{DateTime.Now}: {emailCliente} - {status} - {valor:C} - Pedido {transactionId}\n");

                // Exemplo: atualizar status de pedido no banco
                // PedidoRepository.AtualizarStatus(transactionId, status);

                return new HttpStatusCodeResult(200); // Eduzz espera 200 OK
            }
            catch (Exception ex)
            {
                // Em caso de erro, registrar o log
                System.IO.File.AppendAllText(Server.MapPath("~/App_Data/eduzz_log.txt"),
                    $"{DateTime.Now}: ERRO - {ex.Message}\n");
                return new HttpStatusCodeResult(500);
            }
        }
    }
}