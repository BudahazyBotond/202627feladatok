<?php

use App\Http\Controllers\CountryController;
use App\Http\Controllers\PassController;
use App\Http\Controllers\PriceController;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Route;

Route::get('/user', function (Request $request) {
    return $request->user();
})->middleware('auth:sanctum');

Route::get('/countries', [CountryController::class, "index"])
    ->name("countries.index");
Route::post('/countries', [CountryController::class, "store"])
    ->name("countries.store");
Route::get('/countries/{country}', [CountryController::class, "show"])
    ->whereNumber("country")
    ->name("countries.show");
Route::put('/countries/{country}', [CountryController::class, "update"])
    ->whereNumber("country")
    ->name("countries.update");
Route::delete('/countries/{country}', [CountryController::class, "destroy"])
    ->whereNumber("country")
    ->name("countries.destroy");

Route::get('/passes', [PassController::class, "index"])
    ->name("passes.index");
Route::post('/passes', [PassController::class, "store"])
    ->name("passes.store");
Route::get('/passes/{pass}', [PassController::class, "show"])
    ->whereNumber("pass")
    ->name("passes.show");
Route::put('/passes/{pass}', [PassController::class, "update"])
    ->whereNumber("pass")
    ->name("passes.update");
Route::delete('/passes/{pass}', [PassController::class, "destroy"])
    ->whereNumber("pass")
    ->name("passes.destroy");

Route::get('/prices', [PriceController::class, "index"])
    ->name("prices.index");
Route::post('/prices', [PriceController::class, "store"])
    ->name("prices.store");
Route::get('/prices/{price}', [PriceController::class, "show"])
    ->whereNumber("price")
    ->name("prices.show");
Route::put('/prices/{price}', [PriceController::class, "update"])
    ->whereNumber("price")
    ->name("prices.update");
Route::delete('/prices/{price}', [PriceController::class, "destroy"])
    ->whereNumber("price")
    ->name("prices.destroy");
