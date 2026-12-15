<?php

namespace App\Http\Controllers;

use App\Http\Requests\StorePassRequest;
use App\Http\Requests\UpdatePassRequest;
use App\Http\Resources\PassResource;
use App\Models\Pass;

class PassController extends Controller
{
    /**
     * Display a listing of the resource.
     */
    public function index()
    {
        return PassResource::collection(Pass::with("country", "prices")->get());
    }

    /**
     * Store a newly created resource in storage.
     */
    public function store(StorePassRequest $request)
    {
        $data = $request->validated();
        $pass = Pass::create($data);
        return new PassResource($pass);
    }

    /**
     * Display the specified resource.
     */
    public function show(Pass $pass)
    {
        return new PassResource($pass);
    }

    /**
     * Update the specified resource in storage.
     */
    public function update(UpdatePassRequest $request, Pass $pass)
    {
        $data = $request->validated();
        $pass->update($data);
        return new PassResource($pass);
    }

    /**
     * Remove the specified resource from storage.
     */
    public function destroy(Pass $pass)
    {
        return $pass->delete()
            ? response()->noContent() : abort(500);
    }
}
