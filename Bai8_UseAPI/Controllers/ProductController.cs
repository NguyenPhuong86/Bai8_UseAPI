using Bai8_UseAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bai8_UseAPI.Controllers
{
    public class ProductController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5223/");
        }

        // GET: ProductController
        public ActionResult Index()
        {
            try
            {
                var response = _httpClient.GetAsync("api/Product").Result;
                if (response.IsSuccessStatusCode)
                {
                    var products = response.Content.ReadFromJsonAsync<List<Product>>().Result;
                    return View(products);
                }
                ModelState.AddModelError("", "Không thể lấy danh sách sản phẩm.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
            }

            return View(new List<Product>());


        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            try
            {
                var response = _httpClient.GetAsync($"api/Product/{id}").Result;
                if (response.IsSuccessStatusCode)
                {
                    var product = response.Content.ReadFromJsonAsync<Product>().Result;
                    return View(product);
                }
                ModelState.AddModelError("", "Không tìm thấy sản phẩm.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
            }

            return RedirectToAction("Index");

        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product)
        {
            try
            {
                var response = _httpClient.PostAsJsonAsync("api/Product", product).Result;
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Tạo sản phẩm thất bại.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
            }

            return View(product);


        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            try
            {
                var product = _httpClient.GetFromJsonAsync<Product>($"api/Product/{id}").Result;
                if (product == null)
                {
                    return NotFound();
                }
                return View(product);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi tải sản phẩm: " + ex.Message);
                return RedirectToAction("Index");
            }
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Product product)
        {
            if (id != product.Id)
            {
                ModelState.AddModelError("", "Id không khớp.");
                return View(product);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var response = _httpClient.PutAsJsonAsync($"api/Product/{id}", product).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Cập nhật sản phẩm thất bại.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi: " + ex.Message);
                }
            }
            return View(product);

        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            try
            {
                var product = _httpClient.GetFromJsonAsync<Product>($"api/Product/{id}").Result;
                if (product == null)
                {
                    return NotFound();
                }
                return View(product); // Hiển thị view xác nhận xóa
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi tải sản phẩm: " + ex.Message);
                return RedirectToAction("Index");
            }

        }

        // POST: ProductController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var response = _httpClient.DeleteAsync($"api/Product/{id}").Result;
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("", "Xóa sản phẩm thất bại.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
            }

            // Nếu lỗi, quay lại view Delete (có thể hiển thị lại sản phẩm để xác nhận tiếp)
            var product = _httpClient.GetFromJsonAsync<Product>($"api/Product/{id}").Result;
            return View(product);
        }

    }
    
}
