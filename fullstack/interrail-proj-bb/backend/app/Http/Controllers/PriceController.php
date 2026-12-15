<?php

namespace App\Http\Controllers;

use App\Http\Requests\StorePriceRequest;
use App\Http\Requests\UpdatePriceRequest;
use App\Http\Resources\PriceResource;
use App\Models\Price;

class PriceController extends Controller
{
    /**
     * Display a listing of the resource.
     */
    public function index()
    {
        return PriceResource::collection(Price::with("pass")->get());
    }

    /**
     * Store a newly created resource in storage.
     */
    public function store(StorePriceRequest $request)
    {
        $data = $request->validated();
        $price = Price::create($data);
        return new PriceResource($price);
    }

    /**
     * Display the specified resource.
     */
    public function show(Price $price)
    {
        return new PriceResource($price);
    }

    /**
     * Update the specified resource in storage.
     */
    public function update(UpdatePriceRequest $request, Price $price)
    {
        $data = $request->validated();
        $price->update($data);
        return new PriceResource($price);
    }

    /**
     * Remove the specified resource from storage.
     */
    public function destroy(Price $price)
    {
        return $price->delete()
            ? response()->noContent() : abort(500);
    }
}
