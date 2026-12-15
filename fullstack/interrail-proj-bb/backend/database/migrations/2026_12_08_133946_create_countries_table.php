<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Run the migrations.
     */
    public function up(): void
    {
        Schema::create('countries', function (Blueprint $table) {
            $table->id();
            $table->string("name",100);
            $table->char("category",1);
            $table->string("description",255)->nullable();
            $table->string("flag_image",255)->nullable();
            $table->string("terrain_image",255)->nullable();
            $table->string("hero_image",255)->nullable();
            $table->boolean("is_region")->default(false);
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('countries');
    }
};
