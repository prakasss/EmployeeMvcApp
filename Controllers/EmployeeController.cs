using System;
using Microsoft.AspNetCore.Mvc;
using EmployeeMvcApp.Data;
using EmployeeMvcApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMvcApp.Controllers
{
  public class EmployeeController : Controller
  {
    private readonly AppDbContext _context;

    public EmployeeController(AppDbContext context)
    {
      _context = context;
    }

    // GET: Employee
    public async Task<IActionResult> Index()
    {
      var employees = await _context.Employees.ToListAsync();
      return View(employees);
    }
    // GET: Employee/Create
    public IActionResult Create()
    {
      return View();
    }

    // POST: Employee/Create
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Create([Bind("Id,Name,Department,Salary,JoiningDate")] Employee employee)
    {
      if (ModelState.IsValid)
      {
        _context.Add(employee);
        await _context.SaveChangesAsync();  // This persists to DB
        return RedirectToAction(nameof(Index));
      }
      return View(employee);
    }

    // GET: Employee/Edit/5
    public async Task<IActionResult> Edit(int id)
    {


      var employee = await _context.Employees.FindAsync(id);
      if (employee == null) return NotFound();

      return View(employee);
    }

    // POST: Employee/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Department,Salary,JoiningDate")] Employee employee)
    {
      if (id != employee.Id) return NotFound();
      if (ModelState.IsValid)
      {
        _context.Update(employee);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
      }
      return View(employee);
    }


    //DELETE: Employee/Delete/5
    // GET – display confirmation page
    public async Task<IActionResult> Delete(int id)
    {
      var employee = await _context.Employees.FindAsync(id);
      if (employee == null)
        return NotFound();
      return View(employee);
    }

    // POST – actually delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var employee = await _context.Employees.FindAsync(id);
      if (employee != null)
      {
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
      }
      return RedirectToAction(nameof(Index));
    }

  }
}